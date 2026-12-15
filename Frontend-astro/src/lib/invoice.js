const LABELS = {
  es: {
    invoice: 'Factura simplificada',
    invoiceNumber: 'Folio',
    date: 'Fecha',
    status: 'Estado',
    billTo: 'Cliente',
    email: 'Correo',
    description: 'Descripción',
    quantity: 'Cant.',
    unitPrice: 'Precio unitario',
    amount: 'Importe',
    subtotal: 'Subtotal',
    total: 'Total',
    shipping: 'Dirección de entrega',
    custom: 'Personalización',
    gift: 'Envolver para regalo',
    extra: 'Cargo adicional',
    notes: 'Notas',
    noteText: 'Este documento es un comprobante de compra y no sustituye un CFDI (factura fiscal). Si necesitas factura fiscal, escríbenos con tus datos fiscales.',
    thanks: 'Gracias por apoyar el trabajo hecho a mano.',
    statuses: {
      Pending: 'Pendiente',
      Confirmed: 'Confirmada',
      Shipped: 'Enviada',
      Delivered: 'Entregada',
      Cancelled: 'Cancelada',
    },
  },
  en: {
    invoice: 'Simplified invoice',
    invoiceNumber: 'Invoice no.',
    date: 'Date',
    status: 'Status',
    billTo: 'Customer',
    email: 'Email',
    description: 'Description',
    quantity: 'Qty',
    unitPrice: 'Unit price',
    amount: 'Amount',
    subtotal: 'Subtotal',
    total: 'Total',
    shipping: 'Delivery address',
    custom: 'Customization',
    gift: 'Gift wrap',
    extra: 'Additional charge',
    notes: 'Notes',
    noteText: 'This document is a purchase receipt and does not replace a CFDI (Mexican tax invoice). If you need a tax invoice, contact us with your tax details.',
    thanks: 'Thank you for supporting handmade work.',
    statuses: {
      Pending: 'Pending',
      Confirmed: 'Confirmed',
      Shipped: 'Shipped',
      Delivered: 'Delivered',
      Cancelled: 'Cancelled',
    },
  },
}

function escapeHtml(value) {
  return String(value ?? '')
    .replaceAll('&', '&amp;')
    .replaceAll('<', '&lt;')
    .replaceAll('>', '&gt;')
    .replaceAll('"', '&quot;')
    .replaceAll("'", '&#39;')
}

function formatMoney(amount, currency, locale) {
  return new Intl.NumberFormat(locale === 'en' ? 'en-US' : 'es-MX', {
    style: 'currency',
    currency: currency || 'MXN',
    minimumFractionDigits: 2,
  }).format(Number(amount) || 0)
}

function formatDate(value, locale) {
  return new Date(value).toLocaleDateString(locale === 'en' ? 'en-US' : 'es-MX', {
    year: 'numeric',
    month: 'long',
    day: 'numeric',
  })
}

function statusValue(status) {
  return typeof status === 'string' ? status : status?.value
}

export function buildOrderInvoiceHtml(order, { locale = 'es', customerName = '', customerEmail = '' } = {}) {
  const labels = LABELS[locale] ?? LABELS.es
  const currency = order.currency || order.items?.[0]?.product?.currency || 'MXN'
  const status = statusValue(order.status)

  const rows = (order.items ?? []).map((item) => {
    const product = item.product ?? {}
    const customization = item.customization
    const extra = Number(customization?.additionalPrice) || 0
    const unit = (Number(product.price) || 0) + extra
    const lineTotal = unit * (Number(item.quantity) || 0)
    const details = []

    if (customization?.description) {
      details.push(`${labels.custom}: ${escapeHtml(customization.description)}`)
    }
    if (customization?.isWrap) {
      details.push(labels.gift)
    }
    if (extra > 0) {
      details.push(`${labels.extra}: ${formatMoney(extra, currency, locale)}`)
    }

    return `
      <tr>
        <td>
          <strong>${escapeHtml(product.name || 'Producto')}</strong>
          ${details.length ? `<div class="detail">${details.join(' · ')}</div>` : ''}
        </td>
        <td class="center">${Number(item.quantity) || 0}</td>
        <td class="right">${formatMoney(unit, currency, locale)}</td>
        <td class="right">${formatMoney(lineTotal, currency, locale)}</td>
      </tr>`
  }).join('')

  const calculatedTotal = (order.items ?? []).reduce((sum, item) => {
    const unit = (Number(item.product?.price) || 0) + (Number(item.customization?.additionalPrice) || 0)
    return sum + unit * (Number(item.quantity) || 0)
  }, 0)
  const total = order.total !== undefined && order.total !== null ? Number(order.total) : calculatedTotal
  const address = order.address ?? {}
  const invoiceNumber = `HYA-${String(order.id ?? '').slice(0, 8).toUpperCase()}`

  return `<!doctype html>
<html lang="${locale === 'en' ? 'en' : 'es'}">
<head>
  <meta charset="utf-8" />
  <title>${labels.invoice} ${escapeHtml(invoiceNumber)} · Hilo y Alma</title>
  <style>
    * { box-sizing: border-box; }
    body { margin: 0; padding: 32px; font-family: Arial, Helvetica, sans-serif; color: #2b241e; font-size: 13px; line-height: 1.5; }
    .sheet { max-width: 760px; margin: 0 auto; }
    header { display: flex; justify-content: space-between; gap: 24px; border-bottom: 3px solid #8b3a3a; padding-bottom: 16px; }
    .brand { font-family: Georgia, serif; font-size: 28px; margin: 0; color: #8b3a3a; }
    .brand small { display: block; font-family: Arial, sans-serif; font-size: 12px; color: #6a5f52; margin-top: 4px; }
    .meta { text-align: right; }
    .meta h2 { margin: 0 0 4px; font-family: Georgia, serif; font-size: 18px; }
    .muted { color: #6a5f52; }
    .info { display: flex; justify-content: space-between; gap: 24px; margin: 22px 0; }
    .info h3 { font-size: 11px; text-transform: uppercase; letter-spacing: 0.06em; color: #6a5f52; margin: 0 0 6px; }
    .info p { margin: 2px 0; }
    table { width: 100%; border-collapse: collapse; margin-top: 8px; }
    th { text-align: left; font-size: 11px; text-transform: uppercase; letter-spacing: 0.05em; border-bottom: 2px solid #8b3a3a; padding: 8px; color: #6a5f52; }
    td { border-bottom: 1px solid #e3d8c4; padding: 9px 8px; vertical-align: top; }
    .center { text-align: center; }
    .right { text-align: right; white-space: nowrap; }
    .detail { color: #6a5f52; font-size: 11px; margin-top: 3px; }
    .totals { margin-left: auto; width: 260px; margin-top: 14px; }
    .totals .row { display: flex; justify-content: space-between; padding: 5px 0; }
    .totals .grand { border-top: 2px solid #2b241e; margin-top: 6px; padding-top: 9px; font-size: 17px; font-weight: bold; }
    .status { display: inline-block; border: 1px solid #5f6f52; color: #5f6f52; border-radius: 999px; padding: 2px 10px; font-size: 11px; }
    footer { margin-top: 30px; border-top: 1px dashed #b9a983; padding-top: 14px; color: #6a5f52; font-size: 11px; }
    .thanks { color: #8b3a3a; font-weight: bold; margin-bottom: 8px; }
    @media print {
      body { padding: 0; }
      .sheet { max-width: none; }
    }
  </style>
</head>
<body>
  <div class="sheet">
    <header>
      <div>
        <h1 class="brand">Hilo &amp; Alma<small>${labels.invoice}</small></h1>
      </div>
      <div class="meta">
        <h2>${escapeHtml(invoiceNumber)}</h2>
        <p class="muted">${labels.date}: ${escapeHtml(formatDate(order.createdAt, locale))}</p>
        <p><span class="status">${escapeHtml(labels.statuses[status] || status || '')}</span></p>
      </div>
    </header>

    <div class="info">
      <div>
        <h3>${labels.billTo}</h3>
        <p><strong>${escapeHtml(customerName || 'Cliente')}</strong></p>
        ${customerEmail ? `<p class="muted">${escapeHtml(customerEmail)}</p>` : ''}
      </div>
      <div>
        <h3>${labels.shipping}</h3>
        <p>${escapeHtml(address.street || '')}</p>
        <p>${escapeHtml(address.city || '')}, ${escapeHtml(address.state || '')} ${escapeHtml(address.zipCode || '')}</p>
        <p>${escapeHtml(address.country || '')}</p>
      </div>
    </div>

    <table>
      <thead>
        <tr>
          <th>${labels.description}</th>
          <th class="center">${labels.quantity}</th>
          <th class="right">${labels.unitPrice}</th>
          <th class="right">${labels.amount}</th>
        </tr>
      </thead>
      <tbody>${rows}</tbody>
    </table>

    <div class="totals">
      <div class="row"><span>${labels.subtotal}</span><span>${formatMoney(total, currency, locale)}</span></div>
      <div class="row grand"><span>${labels.total}</span><span>${formatMoney(total, currency, locale)}</span></div>
    </div>

    <footer>
      <p class="thanks">${labels.thanks}</p>
      <p><strong>${labels.notes}:</strong> ${labels.noteText}</p>
    </footer>
  </div>
</body>
</html>`
}

export function openOrderInvoice(order, options = {}) {
  const html = buildOrderInvoiceHtml(order, options)
  const printWindow = window.open('', '_blank')
  if (!printWindow) return false

  printWindow.document.open()
  printWindow.document.write(html)
  printWindow.document.close()
  printWindow.focus()
  printWindow.setTimeout(() => printWindow.print(), 250)
  return true
}

export function downloadOrderInvoice(order, options = {}) {
  const html = buildOrderInvoiceHtml(order, options)
  const blob = new Blob([html], { type: 'text/html;charset=utf-8' })
  const url = URL.createObjectURL(blob)
  const link = document.createElement('a')
  link.href = url
  link.download = `factura-${String(order.id ?? 'pedido').slice(0, 8)}.html`
  document.body.appendChild(link)
  link.click()
  link.remove()
  URL.revokeObjectURL(url)
}
