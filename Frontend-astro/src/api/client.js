const DEFAULT_API_URL = 'http://localhost:4000/'
const PUBLIC_API_URL = import.meta.env.PUBLIC_API_URL || 'http://localhost:14001/graphql'
export const API_URL = import.meta.env.SSR
  ? process.env.API_INTERNAL_URL || import.meta.env.PUBLIC_API_URL || DEFAULT_API_URL
  : import.meta.env.PUBLIC_API_URL || DEFAULT_API_URL

export function resolveImageUrl(imageUrl, publicApiUrl = PUBLIC_API_URL) {
  if (typeof imageUrl !== 'string') return imageUrl

  const localImage = imageUrl.match(
    /^https?:\/\/(?:localhost|127\.0\.0\.1|\[::1\])(?::\d+)?(\/images\/.*)$/i,
  )
  if (!localImage) return imageUrl

  return `${new URL(publicApiUrl).origin}${localImage[1]}`
}

export function normalizeImageUrls(value, publicApiUrl = PUBLIC_API_URL) {
  if (Array.isArray(value)) {
    return value.map((item) => normalizeImageUrls(item, publicApiUrl))
  }
  if (!value || typeof value !== 'object') return value

  return Object.fromEntries(
    Object.entries(value).map(([key, child]) => [
      key,
      key === 'url'
        ? resolveImageUrl(child, publicApiUrl)
        : normalizeImageUrls(child, publicApiUrl),
    ]),
  )
}

export async function gql(query, variables = {}, headers = {}) {
  const res = await fetch(API_URL, {
    method: 'POST',
    headers: { 
      'Content-Type': 'application/json',
      ...headers 
    },
    body: JSON.stringify({ query, variables }),
  })
  const { data, errors } = await res.json()
  if (errors) throw new Error(errors[0].message)
  return normalizeImageUrls(data)
}

export function getGraphQLWebSocketUrl() {
  const url = new URL(API_URL, window.location.href)
  url.protocol = url.protocol === 'https:' ? 'wss:' : 'ws:'
  return url.toString()
}