import { useEffect } from 'react'
import { useAuth } from '../stores/auth'
import { useCartStore } from '../stores/cart'

export default function CartBootstrap() {
  const token = useAuth((state) => state.user?.token)
  const loadFromServer = useCartStore((state) => state.loadFromServer)

  useEffect(() => {
    if (!token) return

    loadFromServer().catch((loadError) => {
      if (navigator.onLine) {
        console.error('No se pudo cargar el carrito guardado:', loadError)
      }
    })
  }, [token, loadFromServer])

  return null
}
