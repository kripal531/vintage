import { useCallback, useEffect, useState } from 'react'
import { ApiError } from '../api/client'

export interface AsyncState<T> {
  data: T | undefined
  error: ApiError | undefined
  loading: boolean
  reload: () => void
  setData: (d: T) => void
}

/** Runs an async loader whenever `deps` change, tracking loading / error / data. Ignores stale responses. */
export function useApi<T>(loader: () => Promise<T>, deps: unknown[]): AsyncState<T> {
  const [data, setData] = useState<T>()
  const [error, setError] = useState<ApiError>()
  const [loading, setLoading] = useState(true)
  const [tick, setTick] = useState(0)

  // eslint-disable-next-line react-hooks/exhaustive-deps
  const load = useCallback(loader, deps)

  useEffect(() => {
    let active = true
    setLoading(true)
    setError(undefined)
    load()
      .then((d) => active && setData(d))
      .catch((e) => active && setError(e instanceof ApiError ? e : new ApiError(0, 'Unexpected error.')))
      .finally(() => active && setLoading(false))
    return () => {
      active = false
    }
  }, [load, tick])

  return { data, error, loading, reload: () => setTick((t) => t + 1), setData }
}
