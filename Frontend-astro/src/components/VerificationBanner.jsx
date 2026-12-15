import { useState } from 'react'
import { resendVerification } from '../api/auth'
import { useAuth } from '../stores/auth'
import { useTranslations } from '../i18n/ui.js'
import '../styles/VerificationBanner.css'

export default function VerificationBanner({ locale = 'es' }) {
  const t = useTranslations(locale)
  const user = useAuth((state) => state.user)
  const [resending, setResending] = useState(false)
  const [message, setMessage] = useState('')

  if (!user?.token || user.emailVerified !== false) return null

  async function handleResend() {
    if (!user.email) {
      setMessage(t('verifica.avisoSinCorreo'))
      return
    }

    setResending(true)
    setMessage('')
    try {
      await resendVerification(user.email)
      setMessage(t('au.verifica.reenviado'))
    } catch (error) {
      setMessage(error.message || t('au.verifica.errReenviar'))
    } finally {
      setResending(false)
    }
  }

  return (
    <div className="verify-banner" role="status">
      <div className="container verify-banner__inner">
        <p className="verify-banner__text">
          <strong>{t('verifica.avisoTitulo')}</strong>{' '}
          {t('verifica.avisoTexto')}
        </p>
        <button
          type="button"
          className="btn verify-banner__button"
          onClick={handleResend}
          disabled={resending}
        >
          {resending ? t('au.verifica.reenviando') : t('au.verifica.reenviar')}
        </button>
        {message && <p className="verify-banner__message">{message}</p>}
      </div>
    </div>
  )
}
