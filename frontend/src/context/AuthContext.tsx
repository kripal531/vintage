import { createContext, useCallback, useContext, useEffect, useMemo, useState, type ReactNode } from 'react'
import { api, setUnauthorizedHandler, tokenStore } from '../api/client'
import type { AuthToken } from '../api/types'

interface AuthUser {
  email: string
  displayName: string | null
  roles: string[]
}

interface AuthState {
  user: AuthUser | null
  checking: boolean
  login: (email: string, password: string) => Promise<void>
  logout: () => Promise<void>
  isAdmin: boolean
}

const AuthContext = createContext<AuthState | null>(null)

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<AuthUser | null>(null)
  const [checking, setChecking] = useState(true)

  const clear = useCallback(() => {
    tokenStore.clear()
    setUser(null)
  }, [])

  useEffect(() => {
    setUnauthorizedHandler(clear)
    if (!tokenStore.get()) {
      setChecking(false)
      return
    }
    api
      .get<AuthUser>('/api/auth/me')
      .then(setUser)
      .catch(clear)
      .finally(() => setChecking(false))
  }, [clear])

  const login = useCallback(async (email: string, password: string) => {
    const t = await api.post<AuthToken>('/api/auth/login', { email, password })
    tokenStore.set(t.token)
    setUser({ email: t.email, displayName: t.displayName, roles: t.roles })
  }, [])

  const logout = useCallback(async () => {
    try {
      await api.post('/api/auth/logout')
    } finally {
      clear()
    }
  }, [clear])

  const value = useMemo(
    () => ({ user, checking, login, logout, isAdmin: !!user?.roles.includes('Admin') }),
    [user, checking, login, logout],
  )
  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}

export function useAuth() {
  const ctx = useContext(AuthContext)
  if (!ctx) throw new Error('useAuth must be used inside AuthProvider')
  return ctx
}
