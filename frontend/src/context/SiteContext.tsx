import { createContext, useContext, useEffect, useState, type ReactNode } from 'react'
import { api } from '../api/client'
import type { SiteSettings } from '../api/types'

const SiteContext = createContext<SiteSettings>({})

/** Loads owner-editable public settings (contact details, social links, hero text) once per visit. */
export function SiteProvider({ children }: { children: ReactNode }) {
  const [settings, setSettings] = useState<SiteSettings>({})
  useEffect(() => {
    api.get<SiteSettings>('/api/settings').then(setSettings).catch(() => setSettings({}))
  }, [])
  return <SiteContext.Provider value={settings}>{children}</SiteContext.Provider>
}

export const useSite = () => useContext(SiteContext)
