import tailwindcss from '@tailwindcss/vite'
import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

export default defineConfig({
  plugins: [react(), tailwindcss()],
  server: {
    // In production Caddy does this, see Caddyfile. The API must know the address of the site to bring people back after the sign-in.
    proxy: { '/api': { target: 'http://127.0.0.1:5080', changeOrigin: false } },
  },
})
