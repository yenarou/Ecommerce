import { clientsClaim } from '@vite-pwa/workbox-swkit/core'
import { cleanupOutdatedCaches, matchPrecache, precacheAndRoute } from '@vite-pwa/workbox-swkit/precaching'
import { registerRoute, setCatchHandler } from '@vite-pwa/workbox-swkit/routing'
import { ExpirationPlugin } from '@vite-pwa/workbox-swkit/expiration'
import { CacheFirst, NetworkFirst, NetworkOnly } from '@vite-pwa/workbox-swkit/strategies'

precacheAndRoute(self.__WB_MANIFEST)
cleanupOutdatedCaches()

const storePagePath = /^\/(?:(?:en|zh-CN)\/)?(?:$|carrito\/?$|categoria\/[^/]+\/?$|products\/[^/]+\/?$)/
const isSameOrigin = ({ url }) => url.origin === self.location.origin
const isNavigation = ({ request }) => request.mode === 'navigate'
const appAssetPath = /\.(?:css|js|mjs|woff2?)$/i

function hashText(text) {
  let hash = 2166136261
  for (let i = 0; i < text.length; i += 1) {
    hash ^= text.charCodeAt(i)
    hash = Math.imul(hash, 16777619)
  }
  return (hash >>> 0).toString(36)
}

async function cacheOfflineEntryPoints() {
  const cache = await caches.open('catalog-pages')
  const queue = ['/', '/carrito', '/en/', '/en/carrito', '/zh-CN/', '/zh-CN/carrito']
  const visited = new Set()

  while (queue.length > 0 && visited.size < 250) {
    const pathname = queue.shift()
    const normalizedPathname = pathname.endsWith('/') && pathname !== '/' ? pathname.slice(0, -1) : pathname
    if (visited.has(normalizedPathname)) continue
    visited.add(normalizedPathname)

    const request = new Request(new URL(normalizedPathname, self.location.origin), {
      credentials: 'same-origin',
    })

    try {
      const response = await fetch(request)
      if (!response.ok) {
        console.warn(`No se pudo guardar ${normalizedPathname} para uso sin conexión (HTTP ${response.status}).`)
        continue
      }

      await cache.put(request, response.clone())

      const contentType = response.headers.get('content-type') || ''
      if (!contentType.includes('text/html')) continue

      const html = await response.text()
      const hrefMatches = html.matchAll(/\bhref=["']([^"'#]+)["']/gi)

      for (const match of hrefMatches) {
        let url
        try {
          url = new URL(match[1], self.location.origin)
        } catch {
          continue
        }

        if (url.origin !== self.location.origin) continue

        const discoveredPath = url.pathname.endsWith('/') && url.pathname !== '/'
          ? url.pathname.slice(0, -1)
          : url.pathname

        if (storePagePath.test(discoveredPath) && !visited.has(discoveredPath)) {
          queue.push(discoveredPath)
        }
      }
    } catch (error) {
      console.warn(`No se pudo guardar ${normalizedPathname} para uso sin conexión.`, error)
    }
  }
}

async function preservePrecachedAppAssets() {
  try {
    const appAssets = await caches.open('app-assets')
    const cacheNames = await caches.keys()

    // Product HTML can outlive a deployment, so keep its hashed CSS/JS before Workbox prunes old precache entries.
    for (const cacheName of cacheNames) {
      if (!cacheName.startsWith('workbox-precache-v2-')) continue

      const precache = await caches.open(cacheName)
      for (const request of await precache.keys()) {
        const url = new URL(request.url)
        if (url.origin !== self.location.origin || !appAssetPath.test(url.pathname)) continue

        const response = await precache.match(request)
        if (!response) continue

        url.searchParams.delete('__WB_REVISION__')
        try {
          await appAssets.put(new Request(url, { credentials: 'same-origin' }), response)
        } catch (error) {
          console.warn(`No se pudo conservar el recurso ${url.pathname} para uso sin conexión.`, error)
        }
      }
    }

    const keys = await appAssets.keys()
    const expiredKeys = keys.slice(0, Math.max(0, keys.length - 200))
    await Promise.all(expiredKeys.map((request) => appAssets.delete(request)))
  } catch (error) {
    console.warn('No se pudieron conservar los estilos y scripts de páginas guardadas.', error)
  }
}

self.addEventListener('install', (event) => {
  event.waitUntil(Promise.all([
    cacheOfflineEntryPoints(),
    preservePrecachedAppAssets(),
  ]))
})

registerRoute(
  ({ request }) => request.method === 'POST',
  handleCatalogGraphQL,
  'POST',
)

registerRoute(
  (request) => isSameOrigin(request) && isNavigation(request) && storePagePath.test(request.url.pathname),
  new NetworkFirst({
    cacheName: 'catalog-pages',
    plugins: [new ExpirationPlugin({ maxEntries: 250, maxAgeSeconds: 7 * 24 * 60 * 60 })],
  }),
)

registerRoute(
  ({ request, url }) => request.method === 'GET'
    && url.origin === self.location.origin
    && ['font', 'script', 'style'].includes(request.destination),
  new CacheFirst({
    cacheName: 'app-assets',
    plugins: [new ExpirationPlugin({ maxEntries: 200, maxAgeSeconds: 30 * 24 * 60 * 60 })],
  }),
)

registerRoute(
  (request) => isSameOrigin(request) && isNavigation(request),
  new NetworkOnly(),
)

registerRoute(
  ({ request }) => request.method === 'GET' && request.destination === 'image',
  new CacheFirst({
    cacheName: 'static-assets',
    plugins: [new ExpirationPlugin({ maxEntries: 100, maxAgeSeconds: 30 * 24 * 60 * 60 })],
  }),
)

async function handleCatalogGraphQL({ request }) {
  const cache = await caches.open('catalog-api')

  try {
    const body = await request.clone().text()
    const isReadOperation = /\b(query|products|categories|category|product)\b/i.test(body)
      && !/\bmutation\b/i.test(body)

    if (!isReadOperation) return fetch(request)

    const syntheticRequest = new Request(
      new URL(`/__catalog_api_cache__/${hashText(body)}?source=graphql`, self.location.origin),
      { method: 'GET', credentials: 'same-origin' },
    )

    try {
      const networkResponse = await fetch(request)
      if (networkResponse.ok) {
        await cache.put(syntheticRequest, networkResponse.clone())
      }
      return networkResponse
    } catch (error) {
      const cachedResponse = await cache.match(syntheticRequest)
      if (cachedResponse) return cachedResponse
      return Response.error()
    }
  } catch (error) {
    return fetch(request)
  }
}

setCatchHandler(async ({ request }) => {
  if (request.mode === 'navigate') {
    return (await matchPrecache('/offline.html')) ?? Response.error()
  }
  return Response.error()
})

self.skipWaiting()
clientsClaim()
