import { jsPDF } from 'jspdf'

const COLORS = {
  brand: [139, 58, 58],
  dark: [43, 36, 30],
  muted: [106, 95, 82],
  line: [227, 216, 196],
  light: [247, 241, 230],
  alert: [176, 42, 42],
}

const LABELS = {
  es: {
    brand: 'Hilo & Alma',
    title: 'Representación impresa de CFDI 4.0',
    document: 'CFDI 4.0',
    folio: 'Folio',
    date: 'Fecha de emisión',
    simulation: 'SIMULACIÓN SIN VALIDEZ FISCAL',
    watermark: 'SIMULACIÓN',
    issuer: 'Emisor',
    receiver: 'Receptor',
    name: 'Nombre',
    rfc: 'RFC',
    regime: 'Régimen fiscal',
    postalCode: 'Código postal',
    use: 'Uso del CFDI',
    issuerName: 'Hilo y Alma (Simulación)',
    paymentForm: 'Forma de pago',
    paymentMethod: 'Método de pago',
    currency: 'Moneda',
    uuid: 'UUID de simulación',
    description: 'Descripción',
    quantity: 'Cant.',
    unitPrice: 'P. unitario',
    amount: 'Importe',
    subtotal: 'Subtotal',
    tax: 'IVA (16%)',
    total: 'Total',
    custom: 'Personalización',
    gift: 'Envoltura para regalo',
    notes: 'Este documento es una representación impresa de un CFDI de simulación. No fue timbrado ante el SAT y no tiene validez fiscal.',
  },
  en: {
    brand: 'Hilo & Alma',
    title: 'Printed representation of CFDI 4.0',
    document: 'CFDI 4.0',
    folio: 'Folio',
    date: 'Issue date',
    simulation: 'SIMULATION — NO TAX VALIDITY',
    watermark: 'SIMULATION',
    issuer: 'Issuer',
    receiver: 'Recipient',
    name: 'Name',
    rfc: 'Tax ID',
    regime: 'Tax regime',
    postalCode: 'Postal code',
    use: 'CFDI use',
    issuerName: 'Hilo y Alma (Simulation)',
    paymentForm: 'Payment form',
    paymentMethod: 'Payment method',
    currency: 'Currency',
    uuid: 'Simulation UUID',
    description: 'Description',
    quantity: 'Qty',
    unitPrice: 'Unit price',
    amount: 'Amount',
    subtotal: 'Subtotal',
    tax: 'VAT (16%)',
    total: 'Total',
    custom: 'Customization',
    gift: 'Gift wrap',
    notes: 'This document is a printed representation of a simulated CFDI. It was not stamped by SAT and has no tax validity.',
  },
}

function round2(value) {
  return Math.round((Number(value) + Number.EPSILON) * 100) / 100
}

function formatMoney(amount, currency, locale) {
  return new Intl.NumberFormat(locale === 'en' ? 'en-US' : 'es-MX', {
    style: 'currency',
    currency: currency || 'MXN',
    minimumFractionDigits: 2,
  }).format(Number(amount) || 0)
}

function formatDate(value, locale) {
  const date = value ? new Date(value) : new Date()
  if (Number.isNaN(date.getTime())) return '—'
  return date.toLocaleString(locale === 'en' ? 'en-US' : 'es-MX', {
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
    hour: '2-digit',
    minute: '2-digit',
  })
}

function buildLines(order, result, labels) {
  const items = order?.items ?? []
  const subtotal = Number(result?.subtotal) || 0
  const tax = Number(result?.taxAmount) || 0
  const rate = subtotal > 0 ? tax / subtotal : 0.16

  const lines = items.map((item) => {
    const product = item.product ?? {}
    const customization = item.customization
    const quantity = Number(item.quantity) || 0
    const unitGross = (Number(product.price) || 0) + (Number(customization?.additionalPrice) || 0)
    const gross = round2(unitGross * quantity)
    const net = round2(gross / (1 + rate))
    const details = []

    if (customization?.description) details.push(`${labels.custom}: ${customization.description}`)
    if (customization?.isWrap) details.push(labels.gift)

    return {
      description: [product.name || 'Producto', ...details].join(' · '),
      quantity,
      amount: net,
    }
  })

  if (lines.length === 0) {
    lines.push({ description: 'Productos y servicios', quantity: 1, amount: round2(subtotal) })
  }

  const difference = round2(subtotal - lines.reduce((sum, line) => sum + line.amount, 0))
  if (difference !== 0) {
    const last = lines[lines.length - 1]
    last.amount = round2(last.amount + difference)
  }

  return lines.map((line) => ({
    ...line,
    unitPrice: line.quantity > 0 ? line.amount / line.quantity : line.amount,
  }))
}

function fitText(doc, text, maxWidth) {
  const value = String(text || '—')
  if (doc.getTextWidth(value) <= maxWidth) return value

  let trimmed = value
  while (trimmed.length > 0 && doc.getTextWidth(`${trimmed}…`) > maxWidth) {
    trimmed = trimmed.slice(0, -1)
  }
  return `${trimmed}…`
}

function drawInfoBox(doc, x, y, width, height, title, rows) {
  doc.setFillColor(...COLORS.light)
  doc.roundedRect(x, y, width, height, 1.5, 1.5, 'F')

  doc.setFont('helvetica', 'bold')
  doc.setFontSize(7.5)
  doc.setTextColor(...COLORS.brand)
  doc.text(title.toUpperCase(), x + 4, y + 5)

  let rowY = y + 10.5
  for (const [label, value] of rows) {
    doc.setFont('helvetica', 'normal')
    doc.setFontSize(7.5)
    doc.setTextColor(...COLORS.muted)
    doc.text(`${label}:`, x + 4, rowY)

    doc.setFont('helvetica', 'bold')
    doc.setTextColor(...COLORS.dark)
    doc.text(fitText(doc, value, width - 31), x + 28, rowY)
    rowY += 4.5
  }
}

function drawTableHeader(doc, y, labels, layout) {
  doc.setFillColor(...COLORS.light)
  doc.rect(layout.margin, y, layout.contentWidth, 7, 'F')

  doc.setFont('helvetica', 'bold')
  doc.setFontSize(8)
  doc.setTextColor(...COLORS.brand)
  doc.text(labels.description, layout.descX, y + 4.7)
  doc.text(labels.quantity, layout.qtyX, y + 4.7, { align: 'right' })
  doc.text(labels.unitPrice, layout.unitX, y + 4.7, { align: 'right' })
  doc.text(labels.amount, layout.amountX, y + 4.7, { align: 'right' })

  return y + 7
}

export function buildCfdiPdf(result, { order, form = {}, locale = 'es' } = {}) {
  const labels = LABELS[locale] ?? LABELS.es
  const currency = order?.currency || 'MXN'
  const doc = new jsPDF({ unit: 'mm', format: 'a4', compress: true })

  const pageWidth = doc.internal.pageSize.getWidth()
  const pageHeight = doc.internal.pageSize.getHeight()
  const margin = 15
  const contentWidth = pageWidth - margin * 2
  const amountX = pageWidth - margin - 2
  const unitX = amountX - 28
  const qtyX = unitX - 22
  const descX = margin + 2
  const layout = {
    margin,
    contentWidth,
    descX,
    qtyX,
    unitX,
    amountX,
    descWidth: qtyX - descX - 6,
  }

  // Watermark drawn first so the invoice content stays readable above it.
  doc.setFont('helvetica', 'bold')
  doc.setFontSize(58)
  doc.setTextColor(238, 232, 222)
  doc.text(labels.watermark, pageWidth / 2, 165, { align: 'center', angle: 35 })

  let y = 18

  doc.setFont('helvetica', 'bold')
  doc.setFontSize(20)
  doc.setTextColor(...COLORS.brand)
  doc.text(labels.brand, margin, y)

  doc.setFont('helvetica', 'normal')
  doc.setFontSize(9)
  doc.setTextColor(...COLORS.muted)
  doc.text(labels.title, margin, y + 5.5)

  doc.setFont('helvetica', 'bold')
  doc.setFontSize(11)
  doc.setTextColor(...COLORS.dark)
  doc.text(labels.document, pageWidth - margin, y, { align: 'right' })

  doc.setFont('helvetica', 'normal')
  doc.setFontSize(8.5)
  doc.setTextColor(...COLORS.muted)
  doc.text(`${labels.folio}: ${result?.folio || '—'}`, pageWidth - margin, y + 5.5, { align: 'right' })
  doc.text(`${labels.date}: ${formatDate(result?.issuedAt, locale)}`, pageWidth - margin, y + 10, { align: 'right' })

  const badgeWidth = 64
  const badgeX = pageWidth - margin - badgeWidth
  const badgeY = y + 13
  doc.setDrawColor(...COLORS.alert)
  doc.setTextColor(...COLORS.alert)
  doc.setLineWidth(0.4)
  doc.roundedRect(badgeX, badgeY, badgeWidth, 6, 1.5, 1.5, 'S')
  doc.setFont('helvetica', 'bold')
  doc.setFontSize(7.5)
  doc.text(labels.simulation, badgeX + badgeWidth / 2, badgeY + 4, { align: 'center' })

  y += 28
  doc.setDrawColor(...COLORS.brand)
  doc.setLineWidth(0.8)
  doc.line(margin, y, pageWidth - margin, y)
  y += 6

  const gap = 6
  const columnWidth = (contentWidth - gap) / 2
  const boxHeight = 34
  drawInfoBox(doc, margin, y, columnWidth, boxHeight, labels.issuer, [
    [labels.name, labels.issuerName],
    [labels.rfc, 'HYA010101AB3'],
    [labels.regime, '601'],
    [labels.postalCode, '44100'],
  ])
  drawInfoBox(doc, margin + columnWidth + gap, y, columnWidth, boxHeight, labels.receiver, [
    [labels.name, form.legalName || '—'],
    [labels.rfc, form.rfc || '—'],
    [labels.regime, form.taxRegime || '—'],
    [labels.postalCode, form.postalCode || '—'],
    [labels.use, form.cfdiUse || '—'],
  ])
  y += boxHeight + 6

  doc.setFont('helvetica', 'normal')
  doc.setFontSize(8)
  doc.setTextColor(...COLORS.muted)
  doc.text(`${labels.paymentForm}: ${form.paymentForm || '03'}`, margin, y)
  doc.text(`${labels.paymentMethod}: PUE`, margin + 55, y)
  doc.text(`${labels.currency}: ${currency}`, margin + 110, y)
  doc.text(`${labels.uuid}: ${result?.uuid || '—'}`, margin, y + 5)
  y += 12

  let rowY = drawTableHeader(doc, y, labels, layout)
  const lines = buildLines(order, result, labels)

  for (const line of lines) {
    doc.setFont('helvetica', 'normal')
    doc.setFontSize(8)
    const descriptionLines = doc.splitTextToSize(line.description, layout.descWidth)
    const rowHeight = Math.max(8, descriptionLines.length * 3.8 + 4)

    if (rowY + rowHeight > pageHeight - 45) {
      doc.addPage()
      rowY = drawTableHeader(doc, 20, labels, layout)
    }

    doc.setTextColor(...COLORS.dark)
    descriptionLines.forEach((text, index) => {
      doc.text(text, descX, rowY + 4.5 + index * 3.8)
    })
    doc.text(String(line.quantity), qtyX, rowY + 4.5, { align: 'right' })
    doc.text(formatMoney(line.unitPrice, currency, locale), unitX, rowY + 4.5, { align: 'right' })
    doc.text(formatMoney(line.amount, currency, locale), amountX, rowY + 4.5, { align: 'right' })

    doc.setDrawColor(...COLORS.line)
    doc.setLineWidth(0.2)
    doc.line(margin, rowY + rowHeight, pageWidth - margin, rowY + rowHeight)
    rowY += rowHeight
  }

  const totalsX = pageWidth - margin - 68
  let totalsY = rowY + 6

  doc.setFont('helvetica', 'normal')
  doc.setFontSize(8.5)
  doc.setTextColor(...COLORS.muted)
  doc.text(labels.subtotal, totalsX, totalsY)
  doc.setTextColor(...COLORS.dark)
  doc.text(formatMoney(result?.subtotal, currency, locale), amountX, totalsY, { align: 'right' })

  totalsY += 6
  doc.setTextColor(...COLORS.muted)
  doc.text(labels.tax, totalsX, totalsY)
  doc.setTextColor(...COLORS.dark)
  doc.text(formatMoney(result?.taxAmount, currency, locale), amountX, totalsY, { align: 'right' })

  totalsY += 3
  doc.setDrawColor(...COLORS.dark)
  doc.setLineWidth(0.5)
  doc.line(totalsX, totalsY, amountX, totalsY)

  totalsY += 7
  doc.setFont('helvetica', 'bold')
  doc.setFontSize(12)
  doc.text(labels.total, totalsX, totalsY)
  doc.text(formatMoney(result?.total, currency, locale), amountX, totalsY, { align: 'right' })

  const footerY = pageHeight - 24
  doc.setDrawColor(...COLORS.line)
  doc.setLineWidth(0.3)
  doc.line(margin, footerY, pageWidth - margin, footerY)

  doc.setFont('helvetica', 'normal')
  doc.setFontSize(7.5)
  doc.setTextColor(...COLORS.muted)
  const footerLines = doc.splitTextToSize(labels.notes, contentWidth)
  doc.text(footerLines, margin, footerY + 5)
  doc.text(
    `${labels.uuid}: ${result?.uuid || '—'}`,
    margin,
    footerY + 5 + footerLines.length * 3.5 + 1,
  )

  return doc
}

export function downloadCfdiPdf(result, options = {}) {
  const doc = buildCfdiPdf(result, options)
  const reference = String(result?.folio || result?.orderId || 'simulacion')
    .replace(/[^A-Za-z0-9_-]/g, '')
    .slice(0, 24)
  doc.save(`cfdi-${reference}.pdf`)
}
