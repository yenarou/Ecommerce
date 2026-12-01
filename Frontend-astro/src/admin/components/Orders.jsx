import React, { useEffect, useState } from 'react'
import { getAdminOrder, getAdminOrders, updateOrderStatus } from '../api/admin'
import { ORDER_STATUSES } from '../lib/config'
import { useTranslations } from '../../i18n/ui.js'

export default function Orders({ locale = 'es' }) {
  const t = useTranslations(locale)
  const [orders, setOrders] = useState([])
  const [error, setError] = useState('')
  const [expandedOrderId, setExpandedOrderId] = useState(null)
  const [orderDetails, setOrderDetails] = useState(null)
  const [detailsLoading, setDetailsLoading] = useState(false)
  const [detailsError, setDetailsError] = useState('')

  async function load() {
    try {
      setOrders(await getAdminOrders())
    } catch (e) {
      setError(e.message)
    }
  }

  useEffect(() => {
    load()
  }, [])

  useEffect(() => {
    if (!expandedOrderId) {
      setOrderDetails(null)
      setDetailsError('')
      setDetailsLoading(false)
      return
    }

    let active = true
    setOrderDetails(null)
    setDetailsError('')
    setDetailsLoading(true)
    getAdminOrder(expandedOrderId)
      .then((details) => {
        if (active) setOrderDetails(details)
      })
      .catch((e) => {
        if (active) setDetailsError(e.message)
      })
      .finally(() => {
        if (active) setDetailsLoading(false)
      })

    return () => {
      active = false
    }
  }, [expandedOrderId])

  async function change(o, status) {
    if (status === o.status) return
    try {
      await updateOrderStatus(o.id, status)
      load()
    } catch (e) {
      setError(e.message)
    }
  }

  function formatMoney(amount, currency) {
    return new Intl.NumberFormat(locale === 'en' ? 'en-US' : 'es-MX', {
      style: 'currency',
      currency: currency || 'MXN',
    }).format(Number(amount))
  }

  return (
    <div className="grid">
      {error && <div className="alert">{error}</div>}

      <div className="card table-wrap">
        <table className="table">
          <thead>
            <tr>
              <th>{t('admin.customer')}</th>
              <th>{t('admin.date')}</th>
              <th>{t('admin.total')}</th>
              <th>{t('admin.status')}</th>
              <th>{t('admin.products')}</th>
              <th>{t('admin.detail')}</th>
            </tr>
          </thead>
          <tbody>
            {orders.map((o) => (
              <React.Fragment key={o.id}>
                <tr>
                  <td>{o.customerName || o.customerEmail || t('admin.noCustomer')}</td>
                  <td>{new Date(o.createdAt).toLocaleString(locale === 'en' ? 'en-US' : 'es-MX')}</td>
                  <td>{formatMoney(o.total, o.currency)}</td>
                  <td>
                    <select className={`status-select status-${o.status.toLowerCase()}`}
                      aria-label={`${t('admin.customerStatus')} ${o.customerName || o.customerEmail || t('admin.order')}`}
                      value={o.status}
                      onChange={(e) => change(o, e.target.value)}
                    >
                      {ORDER_STATUSES.map((s) => (
                        <option key={s} value={s}>{({
                          Pending: t('admin.pendingStatus'),
                          Confirmed: t('admin.confirmedStatus'),
                          Shipped: t('admin.shippedStatus'),
                          Delivered: t('admin.deliveredStatus'),
                          Cancelled: t('admin.cancelledStatus'),
                        })[s] || s}</option>
                      ))}
                    </select>
                  </td>
                  <td>{o.items?.map((i) => `${i.name} x${i.quantity}`).join(', ') || '—'}</td>
                  <td>
                    <button
                      className="btn secondary order-detail-toggle"
                      type="button"
                      aria-expanded={expandedOrderId === o.id}
                      aria-controls={`order-details-${o.id}`}
                      onClick={() => setExpandedOrderId(expandedOrderId === o.id ? null : o.id)}
                    >
                      {expandedOrderId === o.id ? t('admin.hideDetail') : t('admin.showDetail')}
                    </button>
                  </td>
                </tr>
                {expandedOrderId === o.id && (
                  <tr id={`order-details-${o.id}`} className="order-detail-row">
                    <td colSpan={6}>
                      <section className="order-detail" aria-label={`Detalle de la orden de ${o.customerName || o.customerEmail || 'cliente'}`}>
                        {detailsLoading && <p role="status">{t('admin.loadingDetail')}</p>}
                        {detailsError && <div className="alert" role="alert">{detailsError}</div>}
                        {orderDetails?.id === o.id && (
                          <>
                            <div className="order-detail-heading">
                              <div>
                                <h3>{t('admin.orderDetail')}</h3>
                                <p className="muted">{t('admin.order')}: {orderDetails.id}</p>
                                <p>{orderDetails.customerName || t('admin.customer')} · {orderDetails.customerEmail || t('admin.noEmail')}</p>
                              </div>
                              <div>
                                <span className="muted">{t('admin.updated')}</span>
                                <p>{new Date(orderDetails.updatedAt).toLocaleString(locale === 'en' ? 'en-US' : 'es-MX')}</p>
                              </div>
                            </div>
                            <div className="order-detail-items">
                              {orderDetails.items?.map((item) => {
                                const customization = item.customization
                                const unitTotal = Number(item.unitPrice) + Number(customization?.additionalPrice || 0)
                                return (
                                  <article className="order-detail-item" key={item.id}>
                                    <div className="order-detail-item-heading">
                                      <div>
                                        <h4>{item.name}</h4>
                                        <p className="muted">{t('admin.quantity')}: {item.quantity}</p>
                                      </div>
                                      <strong>{formatMoney(unitTotal * item.quantity, orderDetails.currency)}</strong>
                                    </div>
                                    <p>{t('admin.unitPrice')}: {formatMoney(item.unitPrice, orderDetails.currency)}</p>
                                    {customization && (
                                      <div className="order-customization">
                                        <strong>{t('admin.customization')}</strong>
                                        <p>{customization.description || t('admin.noCustomText')}</p>
                                        {customization.isWrap && <span className="badge">{t('admin.giftWrap')}</span>}
                                        {Number(customization.additionalPrice) > 0 && (
                                          <p>{t('admin.extraCost')}: {formatMoney(customization.additionalPrice, orderDetails.currency)}</p>
                                        )}
                                      </div>
                                    )}
                                    {!customization && (
                                      <div className="order-customization">
                                        <strong>{t('admin.customization')}</strong>
                                        <p>{t('admin.noCustomization')}</p>
                                      </div>
                                    )}
                                  </article>
                                )
                              })}
                              {!orderDetails.items?.length && <p className="muted">{t('admin.noProductsOrder')}</p>}
                            </div>
                            <div className="order-detail-total">
                              <span>{t('admin.orderTotal')}</span>
                              <strong>{formatMoney(orderDetails.total, orderDetails.currency)}</strong>
                            </div>
                          </>
                        )}
                      </section>
                    </td>
                  </tr>
                )}
              </React.Fragment>
            ))}
          </tbody>
        </table>

        {!orders.length && <div className="empty">{t('admin.noOrders')}</div>}
      </div>
    </div>
  )
}