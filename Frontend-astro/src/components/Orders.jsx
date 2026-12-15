import { getRelativeLocaleUrl } from 'astro:i18n'
import { useEffect, useState } from 'react'
import { getOrders, ORDER_HISTORY_PAGE_SIZE, requestCfdi } from '../api/orders'
import { useAuth } from '../stores/auth'
import { useTranslations, traducirProducto } from '../i18n/ui.js'
import { downloadOrderInvoice, openOrderInvoice } from '../lib/invoice'
import { downloadCfdiPdf } from '../lib/cfdiDocument'
import { isValidRfc } from '../lib/rfc'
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
  const [activeCfdiOrderId, setActiveCfdiOrderId] = useState(null)
  const [cfdiForm, setCfdiForm] = useState({
    rfc: '',
    legalName: '',
    taxRegime: '',
    postalCode: '',
    cfdiUse: '',
    paymentForm: '',
    email: user?.email ?? '',
  })
  const [cfdiResults, setCfdiResults] = useState({})
  const [cfdiErrors, setCfdiErrors] = useState({})
  const [submittingCfdi, setSubmittingCfdi] = useState(false)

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

  function handleReceipt(order) {
    const options = {
      locale,
      customerName: user?.username ?? '',
      customerEmail: user?.email ?? '',
    }
    if (!openOrderInvoice(order, options)) {
      downloadOrderInvoice(order, options)
    }
  }

  function openCfdiForm(order) {
    setCfdiErrors((current) => ({ ...current, [order.id]: '' }))
    setActiveCfdiOrderId((current) => current === order.id ? null : order.id)
    setCfdiForm((current) => ({ ...current, email: user?.email ?? current.email }))
  }

  function downloadCfdiXml(result, orderId) {
    if (!result?.xml) return
    const url = URL.createObjectURL(new Blob([result.xml], { type: 'application/xml;charset=utf-8' }))
    const link = document.createElement('a')
    link.href = url
    link.download = `cfdi-${String(orderId).slice(0, 8)}.xml`
    document.body.appendChild(link)
    link.click()
    link.remove()
    URL.revokeObjectURL(url)
  }

  async function submitCfdi(event, order) {
    event.preventDefault()
    setCfdiErrors((current) => ({ ...current, [order.id]: '' }))

    if (!isValidRfc(cfdiForm.rfc)) {
      setCfdiErrors((current) => ({ ...current, [order.id]: t('cfdi.invalidRfc') }))
      return
    }

    setSubmittingCfdi(true)

    try {
      const result = await requestCfdi({ orderId: order.id, ...cfdiForm })
      setCfdiResults((current) => ({ ...current, [order.id]: { ...result, request: { ...cfdiForm } } }))
      setActiveCfdiOrderId(null)
    } catch (requestError) {
      setCfdiErrors((current) => ({ ...current, [order.id]: requestError.message || t('ord.facturaError') }))
    } finally {
      setSubmittingCfdi(false)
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
                        onClick={() => handleReceipt(order)}
                        title={t('ord.reciboAyuda')}
                      >
                        {t('ord.recibo')}
                      </button>
                      {['Confirmed', 'Shipped', 'Delivered'].includes(status) && (
                        <button
                          type="button"
                          className="btn btn-primary"
                          onClick={() => openCfdiForm(order)}
                          aria-expanded={activeCfdiOrderId === order.id}
                        >
                          {t('ord.factura')}
                        </button>
                      )}
                    </div>
                  </footer>

                  {cfdiResults[order.id] && (
                    <section className="cfdi-result" aria-live="polite">
                      <h3>{t(cfdiResults[order.id].isSimulation ? 'cfdi.successPreview' : 'cfdi.successIssued')}</h3>
                      {!cfdiResults[order.id].isSimulation && <p>{cfdiResults[order.id].message}</p>}
                      {cfdiResults[order.id].folio && (
                        <p><strong>{t('cfdi.folio')}:</strong> {cfdiResults[order.id].folio}</p>
                      )}
                      {cfdiResults[order.id].uuid && (
                        <p>
                          <strong>{t(cfdiResults[order.id].isSimulation ? 'cfdi.simulatedUuid' : 'cfdi.uuid')}:</strong>{' '}
                          {cfdiResults[order.id].uuid}
                        </p>
                      )}
                      <dl className="cfdi-result__totals">
                        <div><dt>{t(cfdiResults[order.id].isSimulation ? 'cfdi.estimatedSubtotal' : 'cfdi.subtotal')}</dt><dd>${Number(cfdiResults[order.id].subtotal).toFixed(2)} MXN</dd></div>
                        <div><dt>{t(cfdiResults[order.id].isSimulation ? 'cfdi.estimatedTax' : 'cfdi.tax')}</dt><dd>${Number(cfdiResults[order.id].taxAmount).toFixed(2)} MXN</dd></div>
                        <div><dt>{t('cfdi.estimatedTotal')}</dt><dd>${Number(cfdiResults[order.id].total).toFixed(2)} MXN</dd></div>
                      </dl>
                      {cfdiResults[order.id].isSimulation && (
                        <p className="cfdi-warning" role="note">{t('cfdi.warning')}</p>
                      )}
                      {cfdiResults[order.id].isSimulation && (
                        <button
                          type="button"
                          className="btn"
                          onClick={() => downloadCfdiPdf(cfdiResults[order.id], {
                            order,
                            form: cfdiResults[order.id].request ?? cfdiForm,
                            locale,
                          })}
                        >
                          {t('cfdi.downloadPdf')}
                        </button>
                      )}
                      {cfdiResults[order.id].xml && (
                        <button type="button" className="btn" onClick={() => downloadCfdiXml(cfdiResults[order.id], order.id)}>
                          {t('cfdi.downloadXml')}
                        </button>
                      )}
                      {cfdiResults[order.id].pdfUrl && (
                        <a className="btn" href={cfdiResults[order.id].pdfUrl} target="_blank" rel="noreferrer">
                          PDF
                        </a>
                      )}
                    </section>
                  )}

                  {activeCfdiOrderId === order.id && (
                    <form className="cfdi-form" onSubmit={(event) => submitCfdi(event, order)}>
                      <h3>{t('cfdi.formTitle')}</h3>
                      <p className="cfdi-form__notice" role="note">{t('cfdi.formNotice')}</p>
                      <div className="cfdi-form__grid">
                        <label>
                          {t('cfdi.rfc')}
                          <input
                            name="rfc"
                            autoComplete="off"
                            maxLength={13}
                            required
                            value={cfdiForm.rfc}
                            onChange={(event) => setCfdiForm((form) => ({ ...form, rfc: event.target.value.toUpperCase() }))}
                          />
                        </label>
                        <label>
                          {t('cfdi.legalName')}
                          <input
                            name="legalName"
                            autoComplete="organization"
                            maxLength={254}
                            required
                            value={cfdiForm.legalName}
                            onChange={(event) => setCfdiForm((form) => ({ ...form, legalName: event.target.value }))}
                          />
                        </label>
                        <label>
                          {t('cfdi.taxRegime')}
                          <select required value={cfdiForm.taxRegime} onChange={(event) => setCfdiForm((form) => ({ ...form, taxRegime: event.target.value }))}>
                            <option value="">{t('cfdi.regimePlaceholder')}</option>
                            {['601', '603', '605', '612', '616', '626'].map((code) => (
                              <option key={code} value={code}>{t(`cfdi.regime${code}`)}</option>
                            ))}
                          </select>
                        </label>
                        <label>
                          {t('cfdi.postalCode')}
                          <input
                            name="postalCode"
                            inputMode="numeric"
                            autoComplete="postal-code"
                            pattern="[0-9]{5}"
                            maxLength={5}
                            required
                            value={cfdiForm.postalCode}
                            onChange={(event) => setCfdiForm((form) => ({ ...form, postalCode: event.target.value.replace(/\D/g, '') }))}
                          />
                        </label>
                        <label>
                          {t('cfdi.use')}
                          <select required value={cfdiForm.cfdiUse} onChange={(event) => setCfdiForm((form) => ({ ...form, cfdiUse: event.target.value }))}>
                            <option value="">{t('cfdi.usePlaceholder')}</option>
                            {['G01', 'G03', 'I01', 'S01'].map((code) => (
                              <option key={code} value={code}>{t(`cfdi.use${code}`)}</option>
                            ))}
                          </select>
                        </label>
                        <label>
                          {t('cfdi.paymentForm')}
                          <select required value={cfdiForm.paymentForm} onChange={(event) => setCfdiForm((form) => ({ ...form, paymentForm: event.target.value }))}>
                            <option value="">{t('cfdi.paymentPlaceholder')}</option>
                            {['01', '02', '03', '04', '28'].map((code) => (
                              <option key={code} value={code}>{t(`cfdi.payment${code}`)}</option>
                            ))}
                          </select>
                        </label>
                        <label>
                          {t('cfdi.email')}
                          <input
                            name="email"
                            type="email"
                            autoComplete="email"
                            maxLength={254}
                            required
                            value={cfdiForm.email}
                            onChange={(event) => setCfdiForm((form) => ({ ...form, email: event.target.value }))}
                          />
                        </label>
                      </div>
                      {cfdiErrors[order.id] && <p className="cfdi-form__error" role="alert">{cfdiErrors[order.id]}</p>}
                      <div className="cfdi-form__actions">
                        <button type="button" className="btn" onClick={() => setActiveCfdiOrderId(null)} disabled={submittingCfdi}>
                          {t('cfdi.cancel')}
                        </button>
                        <button type="submit" className="btn btn-primary" disabled={submittingCfdi}>
                          {submittingCfdi ? t('cfdi.loading') : t('cfdi.submit')}
                        </button>
                      </div>
                    </form>
                  )}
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