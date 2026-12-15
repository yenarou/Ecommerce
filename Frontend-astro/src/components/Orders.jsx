import { getRelativeLocaleUrl } from 'astro:i18n'
import { useEffect, useState } from 'react'
import { getOrders, ORDER_HISTORY_PAGE_SIZE } from '../api/orders'
import { useAuth } from '../stores/auth'
import { useTranslations, traducirProducto } from '../i18n/ui.js'
import { downloadOrderInvoice, openOrderInvoice } from '../lib/invoice'
import '../styles/Orders.css'

function getStatusValue(status) {
  return typeof status === 'string' ? status : status?.value
}

function getOrderTotal(order) {
  if (order.total !== undefined && order.total !== null) return Number(order.total)
  return (order.items ?? []).reduce((sum, item) => {
    const unit = (Number(item.product?.price) || 0) + (Number(item.customization?.additionalPrice) || 0)
    return sum + unit * (Number(item.quantity) || 0)
  }, 0)
}

function getOrderCurrency(order) {
  return order.currency || order.items?.[0]?.product?.currency || 'MXN'
}

export default function Orders({ locale = 'es' }) {
  const t = useTranslations(locale)
  const user = useAuth((state) => state.user)
  const token = user?.token
  const [orders, setOrders] = useState([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')
  const [hasMore, setHasMore] = useState(false)
  const [loadingMore, setLoadingMore] = useState(false)
  const [loadMoreError, setLoadMoreError] = useState('')

  function formatDate(value) {
    return new Date(value).toLocaleDateString(locale === 'en' ? 'en-US' : 'es-MX', {
      year: 'numeric',
      month: 'long',
      day: 'numeric',
    })
  }

  useEffect(() => {
    let active = true

    if (!token) {
      setOrders([])
      setLoading(false)
      setError('')
      setHasMore(false)
      setLoadMoreError('')
      return () => {
        active = false
      }
    }

    setOrders([])
    setHasMore(false)
    setLoadMoreError('')
    setLoading(true)
    setError('')
    getOrders(token, 0, ORDER_HISTORY_PAGE_SIZE)
      .then((result) => {
        if (active) {
          setOrders(result)
          setHasMore(result.length === ORDER_HISTORY_PAGE_SIZE)
        }
      })
      .catch((requestError) => {
        if (active) setError(requestError.message || t('ord.errCargar'))
      })
      .finally(() => {
        if (active) setLoading(false)
      })

    return () => {
      active = false
    }
  }, [token])

  async function loadMoreOrders() {
    if (!token || loadingMore) return

    setLoadingMore(true)
    setLoadMoreError('')
    try {
      const nextOrders = await getOrders(token, orders.length, ORDER_HISTORY_PAGE_SIZE)
      setOrders((currentOrders) => [...currentOrders, ...nextOrders])
      setHasMore(nextOrders.length === ORDER_HISTORY_PAGE_SIZE)
    } catch (requestError) {
      setLoadMoreError(requestError.message || t('ord.errCargar'))
    } finally {
      setLoadingMore(false)
    }
  }

  function handleInvoice(order) {
    const options = {
      locale,
      customerName: user?.username ?? '',
      customerEmail: user?.email ?? '',
    }
    if (!openOrderInvoice(order, options)) {
      downloadOrderInvoice(order, options)
    }
  }

  return (
    <main className="container orders-page">
      <h1 className="orders-page__title">{t('ord.titulo')}</h1>

      {!token ? (
        <div className="orders-page__message">
          <p>{t('ord.necesitaLogin')}</p>
          <a className="btn btn-primary" href={getRelativeLocaleUrl(locale, '/login')}>{t('auth.login')}</a>
        </div>
      ) : loading ? (
        <p className="orders-page__message" role="status">{t('ord.cargando')}</p>
      ) : error ? (
        <div className="orders-page__message orders-page__message--error" role="alert">
          <p>{error}</p>
        </div>
      ) : orders.length === 0 ? (
        <div className="orders-page__message">
          <p>{t('ord.vacio')}</p>
          <a className="btn btn-primary" href={getRelativeLocaleUrl(locale, '/')}>{t('ord.explorar')}</a>
        </div>
      ) : (
        <>
          <div className="orders-list">
            {orders.map((order) => {
              const status = getStatusValue(order.status)
              const estadoTexto = status && t(`ord.st.${status}`) !== `ord.st.${status}`
                ? t(`ord.st.${status}`)
                : (status || t('ord.desconocido'))

              return (
                <article className="order-card stitch-border" key={order.id}>
                  <header className="order-card__header">
                    <div>
                      <h2>{t('ord.orden')} <span>#{order.id.slice(0, 8)}</span></h2>
                      <p>{t('ord.realizada')} {formatDate(order.createdAt)}</p>
                    </div>
                    <span className={`order-card__status order-card__status--${status?.toLowerCase() || 'unknown'}`}>
                      {estadoTexto}
                    </span>
                  </header>

                  <ul className="order-card__items">
                    {order.items.map((item, index) => {
                      const image = item.product?.images?.[0]
                      const producto = traducirProducto(locale, item.product)

                      return (
                        <li className="order-item" key={item.id}>
                          {image ? (
                            <img
                              className="order-item__image"
                              src={image.url}
                              alt={image.alt || producto.name}
                            />
                          ) : (
                            <div className="order-item__image order-item__image--empty" aria-hidden="true">
                              {t('ord.sinImagen')}
                            </div>
                          )}
                          <div className="order-item__product">
                            <h3>{producto?.name || `${t('ord.articulo')} ${index + 1}`}</h3>
                            {item.product && (
                              <p className="price">
                                ${Number(item.product.price).toFixed(2)} {item.product.currency} {t('cart.cu')}
                              </p>
                            )}
                            {item.customization?.description && (
                              <p>{t('form.personalizacion')}: {item.customization.description}</p>
                            )}
                            {item.customization?.isWrap && <p>{t('form.regalo')}</p>}
                          </div>
                          <div className="order-item__details">
                            <span>{t('form.cantidad')}: {item.quantity}</span>
                            {item.product && (
                              <span className="price">
                                ${(Number(item.product.price) * item.quantity).toFixed(2)} {item.product.currency}
                              </span>
                            )}
                          </div>
                        </li>
                      )
                    })}
                  </ul>

                  <footer className="order-card__footer">
                    <div>
                      <h3>{t('ord.direccion')}</h3>
                      <address>
                        {order.address.street}, {order.address.city}, {order.address.state},{' '}
                        {order.address.zipCode}, {order.address.country}
                      </address>
                    </div>
                    <div className="order-card__actions">
                      <p className="order-card__total">
                        <span>{t('ord.total')}</span>
                        <strong>${getOrderTotal(order).toFixed(2)} {getOrderCurrency(order)}</strong>
                      </p>
                      <button
                        type="button"
                        className="btn"
                        onClick={() => handleInvoice(order)}
                        title={t('ord.facturaAyuda')}
                      >
                        {t('ord.factura')}
                      </button>
                    </div>
                  </footer>
                </article>
              )
            })}
          </div>
          {hasMore && (
            <div className="orders-page__pagination">
              {loadMoreError && (
                <p className="orders-page__message--error" role="alert">{loadMoreError}</p>
              )}
              <button
                type="button"
                className="btn btn-primary"
                onClick={loadMoreOrders}
                disabled={loadingMore}
              >
                {loadingMore ? t('ord.cargando') : t('ord.cargarMas')}
              </button>
            </div>
          )}
        </>
      )}
    </main>
  )
}