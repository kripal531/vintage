import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
  },
  optimizeDeps: {
    // Pre-bundle everything up front so lazily loaded admin routes never trigger a mid-session
    // re-optimisation (which can leave the page with two copies of React).
    include: ['react', 'react-dom', 'react-dom/client', 'react/jsx-runtime', 'react/jsx-dev-runtime', 'react-router-dom'],
    entries: ['index.html', 'src/**/*.tsx'],
  },
})
