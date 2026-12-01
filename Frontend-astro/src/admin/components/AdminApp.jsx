import React, { useEffect, useMemo, useRef, useState } from 'react'
import { useAuth } from '../../stores/auth'
import { useCartStore } from '../../stores/cart'
import Dashboard from './Dashboard.jsx'
import Products from './Products.jsx'
import Categories from './Categories.jsx'
import Orders from './Orders.jsx'
import Graphs from './Graphs.jsx'
import Inventory from './Inventory.jsx'
import { useTranslations, rutaLocal } from '../../i18n/ui.js'

export default function AdminApp({ locale = 'es' }) {
  const t = useTranslations(locale)
  const links = [
    ['dashboard', t('admin.dashboard')],
    ['products', t('admin.products')],
    ['categories', t('admin.categories')],
    ['orders', t('admin.orders')],
    ['graphs', t('admin.graphs')],
    ['inventory', t('admin.inventory')],
  ]
  const user = useAuth((s) => s.user)
  const logout = useAuth((s) => s.logout)
  const clearCart = useCartStore((s) => s.clearCart)
  const [section, setSection] = useState('dashboard')
  const saliendo = useRef(false)

  const esAdmin = user?.rol === 'Admin'

  useEffect(() => {
    if (saliendo.current) return
    if (!user) window.location.href = rutaLocal(locale, '/login')
    else if (!esAdmin) window.location.href = rutaLocal(locale, '/')
  }, [user, esAdmin, locale])

  const current = useMemo(() => links.find((x) => x[0] === section)?.[1] || t('admin.dashboard'), [section, locale])

  if (!esAdmin) return null

  function handleLogout() {
    saliendo.current = true
    logout()
    clearCart()
    window.location.href = rutaLocal(locale, '/')
  }

  function changeLanguage(nextLocale) {
    window.location.href = nextLocale === 'en' ? '/en/admin' : '/admin'
  }

  return (
    <div className="admin-shell">
      <aside className="sidebar">
        <div className="brand">Hilo y Alma <span> <br></br>{t('admin.panel')}</span></div>
        <nav className="nav">
          {links.map(([id, label]) => (
            <a href={`#${id}`} className={section === id ? 'active' : ''} onClick={(e) => { e.preventDefault(); setSection(id) }} key={id}>{label}</a>
          ))}
        </nav>
      </aside>
      <main className="main">
        <div className="mobile-nav">
          {links.map(([id, label]) => (
            <button className="btn secondary" onClick={() => setSection(id)} key={id}>{label}</button>
          ))}
        </div>
        <div className="topbar">
          <h1>{current}</h1>
          <a href={rutaLocal(locale, '/')} className="btn secondary">{t('admin.store')}</a>
          <div className="admin-language" aria-label={t('admin.idioma')}>
            <button type="button" className="btn secondary" aria-pressed={locale === 'es'} onClick={() => changeLanguage('es')}>ES</button>
            <button type="button" className="btn secondary" aria-pressed={locale === 'en'} onClick={() => changeLanguage('en')}>EN</button>
          </div>
          <button className="btn secondary" onClick={handleLogout}>{t('admin.logout')}</button>
        </div>
        {section === 'dashboard' && <Dashboard locale={locale} />}
        {section === 'products' && <Products locale={locale} />}
        {section === 'categories' && <Categories locale={locale} />}
        {section === 'orders' && <Orders locale={locale} />}
        {section === 'graphs' && <Graphs locale={locale} />}
        {section === 'inventory' && <Inventory locale={locale} />}
      </main>
    </div>
  )
}