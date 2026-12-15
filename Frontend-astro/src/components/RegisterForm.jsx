import { useState } from 'react'
import { register, resendVerification } from '../api/auth'
import GoogleButton from './GoogleButton.jsx'
import { useTranslations, rutaLocal } from '../i18n/ui.js'
import '../styles/Auth.css'

export default function RegisterForm({ locale = 'es' }) {
  const t = useTranslations(locale)
  const [form, setForm] = useState({ username: '', email: '', password: '', confirm: '' })
  const [error, setError] = useState('')
  const [loading, setLoading] = useState(false)
  const [sentTo, setSentTo] = useState('')
  const [resending, setResending] = useState(false)
  const [resendMessage, setResendMessage] = useState('')

  function handleChange(e) {
    const { name, value } = e.target
    setForm((prev) => ({ ...prev, [name]: value }))
  }

  async function handleSubmit(e) {
    e.preventDefault()
    setError('')

    if (form.password.length < 6) {
      setError(t('au.errPassCorta'))
      return
    }
    if (form.password !== form.confirm) {
      setError(t('au.errPassNo'))
      return
    }

    setLoading(true)
    try {
      const result = await register(form.username, form.email, form.password)
      setSentTo(result.email || form.email)
      setLoading(false)
    } catch (err) {
      setError(err.message || t('au.errReg'))
      setLoading(false)
    }
  }

  async function handleResend() {
    setResending(true)
    setResendMessage('')
    try {
      await resendVerification(sentTo)
      setResendMessage(t('au.verifica.reenviado'))
    } catch (err) {
      setResendMessage(err.message || t('au.verifica.errReenviar'))
    } finally {
      setResending(false)
    }
  }

  if (sentTo) {
    return (
      <div className="container auth-page auth-page--notice">
        <h1 className="auth-page__title">{t('au.verifica.titulo')}</h1>
        <p className="auth-notice__text">
          {t('au.verifica.texto').replace('{email}', sentTo)}
        </p>
        <p className="auth-notice__hint">{t('au.verifica.spam')}</p>

        {resendMessage && <p className="auth-notice__message" role="status">{resendMessage}</p>}

        <div className="auth-notice__actions">
          <button type="button" className="btn" onClick={handleResend} disabled={resending}>
            {resending ? t('au.verifica.reenviando') : t('au.verifica.reenviar')}
          </button>
          <a className="btn btn-primary" href={rutaLocal(locale, '/login')}>
            {t('au.iniciaSesion')}
          </a>
        </div>
      </div>
    )
  }

  return (
    <div className="container auth-page">
      <h1 className="auth-page__title">{t('au.reg.titulo')}</h1>

      <form className="auth-form" onSubmit={handleSubmit}>
        <div className="auth-form__field">
          <label htmlFor="username">{t('au.usuario')}</label>
          <input id="username" name="username" type="text" required autoComplete="username" value={form.username} onChange={handleChange} />
        </div>
        <div className="auth-form__field">
          <label htmlFor="email">{t('au.correo')}</label>
          <input id="email" name="email" type="email" required autoComplete="email" value={form.email} onChange={handleChange} />
        </div>
        <div className="auth-form__field">
          <label htmlFor="password">{t('au.password')}</label>
          <input id="password" name="password" type="password" required autoComplete="new-password" value={form.password} onChange={handleChange} />
        </div>
        <div className="auth-form__field">
          <label htmlFor="confirm">{t('au.confirmar')}</label>
          <input id="confirm" name="confirm" type="password" required autoComplete="new-password" value={form.confirm} onChange={handleChange} />
        </div>

        {error && <p className="auth-form__error" role="alert">{error}</p>}

        <p className="auth-form__legal">
          {t('au.acepto')}{' '}
          <a href={rutaLocal(locale, '/terminos')}>{t('footer.terminos')}</a>{' '}
          {t('au.y')}{' '}
          <a href={rutaLocal(locale, '/privacidad')}>{t('footer.privacidad')}</a>.
        </p>

        <button type="submit" className="btn btn-primary auth-form__submit" disabled={loading}>
          {loading ? t('au.creando') : t('au.reg.titulo')}
        </button>
      </form>

      <p className="auth-page__divider">{t('au.o')}</p>
      <GoogleButton locale={locale} />

      <p className="auth-page__switch">
        {t('au.yaCuenta')} <a href={rutaLocal(locale, '/login')}>{t('au.iniciaSesion')}</a>
      </p>
    </div>
  )
}
