export function getRelativeLocaleUrl(locale, route) {
  return `${locale === 'en' ? '/en' : ''}${route}`
}
