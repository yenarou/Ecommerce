import { defineConfig } from 'vitest/config'
import { fileURLToPath } from 'node:url'

export default defineConfig({
  resolve: {
    dedupe: ['react', 'react-dom'],
    alias: {
      'astro:i18n': fileURLToPath(new URL('./test/mocks/astro-i18n.js', import.meta.url)),
    },
  },
  test: {
    environment: 'jsdom',
    setupFiles: ['./test/setup.js'],
    restoreMocks: true,
  },
})
