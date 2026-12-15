import './AccountSettings.css'
import { useEffect, useState } from 'react'
import { useAuth } from '../stores/auth'
import { useCartStore } from '../stores/cart'
import { deleteAccount, getMe, updateAccount } from '../api/auth'

const copy = {
  es: {
    title: 'Mi cuenta', subtitle: 'Administra tus datos y preferencias.', name: 'Nombre', email: 'Correo electrónico', emailHelp: 'El correo se usa para iniciar sesión y no puede cambiarse aquí.', marketing: 'Quiero recibir novedades y promociones por correo', save: 'Guardar cambios', saving: 'Guardando...', saved: 'Cambios guardados', danger: 'Zona de peligro', dangerText: 'Eliminar tu cuenta borrará permanentemente tu acceso y datos personales.', delete: 'Eliminar mi cuenta', deleting: 'Eliminando...', confirm: '¿Seguro que quieres eliminar tu cuenta? Esta acción no se puede deshacer.', login: 'Debes iniciar sesión para ver tu cuenta.', loginLink: 'Iniciar sesión', loading: 'Cargando…', error: 'No se pudieron guardar los cambios.',
  },
  en: {
    title: 'My account', subtitle: 'Manage your details and preferences.', name: 'Name', email: 'Email address', emailHelp: 'This email is used to sign in and cannot be changed here.', marketing: 'I want to receive news and promotions by email', save: 'Save changes', saving: 'Saving...', saved: 'Changes saved', danger: 'Danger zone', dangerText: 'Deleting your account permanently removes your access and personal data.', delete: 'Delete my account', deleting: 'Deleting...', confirm: 'Are you sure you want to delete your account? This cannot be undone.', login: 'You must sign in to view your account.', loginLink: 'Sign in', loading: 'Loading…', error: 'Changes could not be saved.',
  },
}

export default function AccountSettings({ locale = 'es' }) {
  const t = copy[locale] || copy.es
  const user = useAuth((state) => state.user)
  const setUser = useAuth((state) => state.setUser)
  const logout = useAuth((state) => state.logout)
  const clearCart = useCartStore((state) => state.clearCart)
  const [username, setUsername] = useState('')
  const [email, setEmail] = useState('')
  const [receiveEmails, setReceiveEmails] = useState(false)
  const [loading, setLoading] = useState(true)
  const [saving, setSaving] = useState(false)
  const [deleting, setDeleting] = useState(false)
  const [message, setMessage] = useState('')

  useEffect(() => {
    if (!user?.token) {
      setLoading(false)
      return
    }
    getMe(user.token)
      .then((me) => {
        if (!me) {
          logout()
          clearCart()
          return
        }
        setUsername(me.username || '')
        setEmail(me.email || '')
        setReceiveEmails(Boolean(me.receiveEmails))
        setUser({ ...user, ...me })
      })
      .catch(() => setMessage(t.error))
      .finally(() => setLoading(false))
  }, [user?.token])

  async function handleSave(event) {
    event.preventDefault()
    setSaving(true)
    setMessage('')
    try {
      const me = await updateAccount(user.token, username.trim(), receiveEmails)
      setUser({ ...user, ...me })
      setMessage(t.saved)
    } catch (error) {
      setMessage(error.message || t.error)
    } finally {
      setSaving(false)
    }
  }

  async function handleDelete() {
    if (!window.confirm(t.confirm)) return
    setDeleting(true)
    try {
      await deleteAccount(user.token)
      logout()
      clearCart()
      window.location.href = locale === 'en' ? '/en/' : '/'
    } catch (error) {
      setMessage(error.message)
      setDeleting(false)
    }
  }

  if (!user) {
    return (
      <main className="container account-page">
        <section className="account-card account-card--empty">
          <p className="account-eyebrow">Hilo y Alma</p>
          <h1>{t.title}</h1>
          <p className="account-card__text">{t.login}</p>
          <a className="account-button" href={locale === 'en' ? '/en/login' : '/login'}>{t.loginLink}</a>
        </section>
      </main>
    )
  }

  return (
    <main className="container account-page">
      <header className="account-header">
        <p className="account-eyebrow">Hilo y Alma</p>
        <h1>{t.title}</h1>
        <p className="account-subtitle">{t.subtitle}</p>
      </header>

      <section className="account-card">
        {loading ? (
          <p className="account-loading" role="status">{t.loading}</p>
        ) : (
          <form onSubmit={handleSave} className="account-form">
            <label className="account-field">
              <span>{t.name}</span>
              <input value={username} onChange={(e) => setUsername(e.target.value)} minLength="2" maxLength="100" required />
            </label>
            <label className="account-field">
              <span>{t.email}</span>
              <input value={email} type="email" disabled />
              <small>{t.emailHelp}</small>
            </label>
            <label className="account-switch">
              <input type="checkbox" checked={receiveEmails} onChange={(e) => setReceiveEmails(e.target.checked)} />
              <span>{t.marketing}</span>
            </label>
            {message && (
              <p
                className={`account-message ${message === t.saved ? 'account-message--success' : 'account-message--error'}`}
                role="status"
              >
                {message}
              </p>
            )}
            <button className="account-button" type="submit" disabled={saving}>
              {saving ? t.saving : t.save}
            </button>
          </form>
        )}
      </section>

      <section className="account-card account-danger">
        <div className="account-danger__body">
          <h2>{t.danger}</h2>
          <p>{t.dangerText}</p>
        </div>
        <button className="account-button account-button--danger" type="button" onClick={handleDelete} disabled={deleting}>
          {deleting ? t.deleting : t.delete}
        </button>
      </section>
    </main>
  )
}
