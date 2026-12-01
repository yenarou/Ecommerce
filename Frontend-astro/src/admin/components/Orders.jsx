import React, { useEffect, useState } from 'react'
import { getAdminOrder, getAdminOrders, updateOrderStatus } from '../api/admin'
import { ORDER_STATUSES, STATUS_LABELS } from '../lib/config'

export default function Orders() {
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
    return new Intl.NumberFormat('es-MX', {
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
              <th>Cliente</th>
              <th>Fecha</th>
              <th>Total</th>
              <th>Estado</th>
              <th>Productos</th>
              <th>Detalle</th>
            </tr>
          </thead>
          <tbody>
            {orders.map((o) => (
              <React.Fragment key={o.id}>
                <tr>
                  <td>{o.customerName || o.customerEmail || 'Sin cliente'}</td>
                  <td>{new Date(o.createdAt).toLocaleString('es-MX')}</td>
                  <td>{formatMoney(o.total, o.currency)}</td>
                  <td>
                    <select className={`status-select status-${o.status.toLowerCase()}`}
                      aria-label={`Estado de ${o.customerName || o.customerEmail || 'la orden'}`}
                      value={o.status}
                      onChange={(e) => change(o, e.target.value)}
                    >
                      {ORDER_STATUSES.map((s) => (
                        <option key={s} value={s}>{STATUS_LABELS[s] || s}</option>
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
                      {expandedOrderId === o.id ? 'Ocultar detalle' : 'Ver detalle'}
                    </button>
                  </td>
                </tr>
                {expandedOrderId === o.id && (
                  <tr id={`order-details-${o.id}`} className="order-detail-row">
                    <td colSpan={6}>
                      <section className="order-detail" aria-label={`Detalle de la orden de ${o.customerName || o.customerEmail || 'cliente'}`}>
                        {detailsLoading && <p role="status">Cargando detalle de la orden…</p>}
                        {detailsError && <div className="alert" role="alert">{detailsError}</div>}
                        {orderDetails?.id === o.id && (
                          <>
                            <div className="order-detail-heading">
                              <div>
                                <h3>Detalle de la orden</h3>
                                <p className="muted">Orden: {orderDetails.id}</p>
                                <p>{orderDetails.customerName || 'Cliente'} · {orderDetails.customerEmail || 'Sin correo'}</p>
                              </div>
                              <div>
                                <span className="muted">Última actualización</span>
                                <p>{new Date(orderDetails.updatedAt).toLocaleString('es-MX')}</p>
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
                                        <p className="muted">Cantidad: {item.quantity}</p>
                                      </div>
                                      <strong>{formatMoney(unitTotal * item.quantity, orderDetails.currency)}</strong>
                                    </div>
                                    <p>Precio unitario: {formatMoney(item.unitPrice, orderDetails.currency)}</p>
                                    {customization && (
                                      <div className="order-customization">
                                        <strong>Personalización</strong>
                                        <p>{customization.description || 'Sin texto personalizado'}</p>
                                        {customization.isWrap && <span className="badge">Envolver para regalo</span>}
                                        {Number(customization.additionalPrice) > 0 && (
                                          <p>Costo adicional: {formatMoney(customization.additionalPrice, orderDetails.currency)}</p>
                                        )}
                                      </div>
                                    )}
                                    {!customization && (
                                      <div className="order-customization">
                                        <strong>Personalización</strong>
                                        <p>Sin personalización adicional</p>
                                      </div>
                                    )}
                                  </article>
                                )
                              })}
                              {!orderDetails.items?.length && <p className="muted">Esta orden no tiene productos registrados.</p>}
                            </div>
                            <div className="order-detail-total">
                              <span>Total de la orden</span>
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

        {!orders.length && <div className="empty">No hay órdenes.</div>}
      </div>
    </div>
  )
}