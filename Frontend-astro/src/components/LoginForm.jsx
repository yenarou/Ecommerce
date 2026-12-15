import { getRelativeLocaleUrl } from 'astro:i18n'
import { useState } from 'react'
import { login, resendVerification, EmailNotVerifiedError } from '../api/auth'
import { useAuth } from '../stores/auth'
import { useCartStore } from '../stores/cart'
import GoogleButton from './GoogleButton.jsx'
import { useTranslations } from '../i18n/ui.js'
import '../styles/Auth.css'

export default function LoginForm({ locale = 'es' }) {
  const t = useTranslations(locale)
  const setUser = useAuth((s) => s.setUser)
  const [form, setForm] = useState({ email: '', password: '' })
  const [error, setError] = useState('')
  const [loading, setLoading] = useState(false)
  const [unverifiedEmail, setUnverifiedEmail] = useState('')
  const [resending, setResending] = useState(false)
  const [resendMessage, setResendMessage] = useState('')

  function handleChange(e) {
    const { name, value } = e.target
    setForm((prev) => ({ ...prev, [name]: value }))
  }

  async function handleSubmit(e) {
    e.preventDefault()
    setError('')
    setUnverifiedEmail('')
    setResendMessage('')
    setLoading(true)
    try {
      const user = await login(form.email, form.password)
      setUser(user)
      await useCartStore.getState().loadFromServer()
      window.location.href = user.rol === 'Admin'
        ? (locale === 'en' ? '/en/admin' : '/admin')
        : getRelativeLocaleUrl(locale, '/')
    } catch (err) {
      setError(err.message || t('au.errLogin'))
      if (err instanceof EmailNotVerifiedError || err.code === 'email_not_verified') {
        setUnverifiedEmail(err.email || form.email)
      }
      setLoading(false)
    }
  }

  async function handleResend() {
    setResending(true)
    setResendMessage('')
    try {
      await resendVerification(unverifiedEmail)
      setResendMessage(t('au.verifica.reenviado'))
    } catch (err) {
      setResendMessage(err.message || t('au.verifica.errReenviar'))
    } finally {
      setResending(false)
    }
  }

  return (
    <div className="container auth-page">
      <h1 className="auth-page__title">{t('au.login.titulo')}</h1>

      <form className="auth-form" onSubmit={handleSubmit}>
        <div className="auth-form__field">
          <label htmlFor="email">{t('au.correo')}</label>
          <input id="email" name="email" type="email" required autoComplete="email" value={form.email} onChange={handleChange} />
        </div>
        <div className="auth-form__field">
          <label htmlFor="password">{t('au.password')}</label>
          <input id="password" name="password" type="password" required autoComplete="current-password" value={form.password} onChange={handleChange} />
        </div>

        {error && <p className="auth-form__error" role="alert">{error}</p>}

        {unverifiedEmail && (
          <div className="auth-resend">
            <button type="button" className="btn" onClick={handleResend} disabled={resending}>
              {resending ? t('au.verifica.reenviando') : t('au.verifica.reenviar')}
            </button>
            {resendMessage && <p className="auth-resend__message" role="status">{resendMessage}</p>}
          </div>
        )}

        <button type="submit" className="btn btn-primary auth-form__submit" disabled={loading}>
          {loading ? t('au.entrando') : t('au.entrar')}
        </button>
      </form>

      <p className="auth-page__divider">{t('au.o')}</p>
      <GoogleButton locale={locale} />

      <p className="auth-page__switch">
        {t('au.sinCuenta')} <a href={getRelativeLocaleUrl(locale, '/registro')}>{t('au.registrate')}</a>
      </p>
    </div>
  )
}
