import React, { useEffect, useState } from 'react'
import { getAdminProducts, getStockMovements, adjustProductStock } from '../api/admin'
import { useTranslations } from '../../i18n/ui.js'

const LOW_STOCK = 3

function StockBadge({ stock }) {
  const low = stock <= LOW_STOCK
  return (
    <span
      style={{
        padding: '2px 10px',
        borderRadius: 999,
        fontWeight: 600,
        fontSize: 13,
        background: low ? '#fee2e2' : '#d1fae5',
        color: low ? '#991b1b' : '#065f46',
      }}
    >
      {stock}
    </span>
  )
}

export default function Inventory({ locale = 'es' }) {
  const t = useTranslations(locale)
  const [products, setProducts] = useState([])
  const [movements, setMovements] = useState([])
  const [filter, setFilter] = useState('')
  const [error, setError] = useState('')

  async function load() {
    try {
      setError('')
      setProducts(await getAdminProducts())
      setMovements(await getStockMovements(filter || null, 100))
    } catch (e) {
      setError(e.message)
    }
  }

  useEffect(() => {
    load()
  }, [filter])

  async function adjust(p) {
    const input = prompt(
      `${t('admin.adjustStock')} "${p.name}" (${t('admin.stock')}: ${p.stock}).\n${locale === 'en' ? 'Enter a positive number to add or a negative number to subtract:' : 'Escribe un número positivo para sumar o negativo para restar:'}`
    )
    if (input === null) return

    const qty = Number.parseInt(input, 10)
    if (!Number.isInteger(qty) || qty === 0) {
      setError(locale === 'en' ? 'Enter a non-zero whole number.' : 'Escribe un número entero distinto de cero.')
      return
    }

    try {
      await adjustProductStock(p.id, qty)
      load()
    } catch (e) {
      setError(e.message)
    }
  }

  return (
    <div className="grid">
      {error && <div className="alert">{error}</div>}

      <div className="card table-wrap">
        <h3>{t('admin.stockTitle')}</h3>
        <table className="table">
          <thead>
            <tr>
              <th>{t('admin.name')}</th>
              <th>{t('admin.category')}</th>
              <th>{t('admin.stock')}</th>
              <th>{t('admin.actions')}</th>
            </tr>
          </thead>
          <tbody>
            {[...products]
              .sort((a, b) => a.stock - b.stock)
              .map((p) => (
                <tr key={p.id}>
                  <td>{p.name}</td>
                  <td>{p.categoryName}</td>
                  <td><StockBadge stock={p.stock} /></td>
                  <td>
                    <button className="btn secondary" onClick={() => adjust(p)}>
                      {t('admin.adjust')}
                    </button>
                  </td>
                </tr>
              ))}
          </tbody>
        </table>
        {!products.length && <div className="empty">{t('admin.noProducts')}</div>}
      </div>

      <div className="card table-wrap">
        <div className="actions">
          <h3 style={{ flex: 1 }}>{t('admin.movements')}</h3>
          <select value={filter} onChange={(e) => setFilter(e.target.value)}>
            <option className="hammersmithOdeon" value="">{t('admin.allProducts')}</option>
            {products.map((p) => (
              <option key={p.id} value={p.id}>{p.name}</option>
            ))}
          </select>
        </div>
        <table className="table">
          <thead>
            <tr>
              <th>{t('admin.date')}</th>
              <th>{t('admin.name')}</th>
              <th>{t('admin.quantity')}</th>
              <th>{t('admin.reason')}</th>
              <th>{t('admin.user')}</th>
            </tr>
          </thead>
          <tbody>
            {movements.map((m) => (
              <tr key={m.id}>
                <td>{new Date(m.createdAt).toLocaleString(locale === 'en' ? 'en-US' : 'es-MX')}</td>
                <td>{m.productName}</td>
                <td style={{ fontWeight: 600, color: m.quantity > 0 ? '#065f46' : '#991b1b' }}>
                  {m.quantity > 0 ? `+${m.quantity}` : m.quantity}
                </td>
                <td>{{
                  Initial: t('admin.initial'),
                  Sale: t('admin.sale'),
                  Purchase: t('admin.purchase'),
                  Adjustment: t('admin.manual'),
                  Cancellation: t('admin.cancellation'),
                }[m.reason] || m.reason}</td>
                <td>{m.createdBy}</td>
              </tr>
            ))}
          </tbody>
        </table>
        {!movements.length && <div className="empty">{t('admin.noMovements')}</div>}
      </div>
    </div>
  )
}