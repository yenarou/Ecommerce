import { getRelativeLocaleUrl } from 'astro:i18n'
import { useEffect, useState } from 'react'
import { verifyEmail } from '../api/auth'
import { useTranslations } from '../i18n/ui.js'
import '../styles/Auth.css'

export default function VerifyEmail({ locale = 'es' }) {
  const t = useTranslations(locale)
  const [status, setStatus] = useState('loading')
  const [message, setMessage] = useState('')

  useEffect(() => {
    const token = new URLSearchParams(window.location.search).get('token')

    if (!token) {
      setStatus('error')
      setMessage(t('verifica.errToken'))
      return
    }

    let active = true
    verifyEmail(token)
      .then((result) => {
        if (!active) return
        setStatus('ok')
        setMessage(result?.message || t('verifica.ok'))
      })
      .catch((error) => {
        if (!active) return
        setStatus('error')
        setMessage(error.message || t('verifica.err'))
      })

    return () => {
      active = false
    }
  }, [locale])

  return (
    <main className="container auth-page auth-page--notice">
      <h1 className="auth-page__title">
        {status === 'ok' ? t('verifica.okTitulo') : t('verifica.titulo')}
      </h1>

      {status === 'loading' ? (
        <p className="auth-notice__text" role="status">{t('verifica.cargando')}</p>
      ) : (
        <>
          <p className={status === 'ok' ? 'auth-notice__text' : 'auth-form__error'} role={status === 'error' ? 'alert' : 'status'}>
            {message}
          </p>
          <div className="auth-notice__actions">
            {status === 'ok' ? (
              <a className="btn btn-primary" href={getRelativeLocaleUrl(locale, '/login')}>
                {t('au.iniciaSesion')}
              </a>
            ) : (
              <a className="btn" href={getRelativeLocaleUrl(locale, '/login')}>
                {t('verifica.volverLogin')}
              </a>
            )}
          </div>
        </>
      )}
    </main>
  )
}
