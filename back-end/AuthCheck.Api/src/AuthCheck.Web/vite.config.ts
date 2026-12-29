import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import tailwindcss from '@tailwindcss/vite'
import path from 'path'

// Find the target URL injected by .NET Aspire
const backendTarget = 
  process.env['services__authcheck-api__https__0'] ||
  process.env['services__authcheck-api__http__0'] ||
  process.env['services__authcheck_api__https__0'] ||
  process.env['services__authcheck_api__http__0'] ||
  process.env['SERVICES__AUTHCHECK_API__HTTPS__0'] ||
  process.env['SERVICES__AUTHCHECK_API__HTTP__0'] ||
  'https://localhost:7125'; // Correct fallback matching launchSettings.json (HTTPS)

console.log('Environment variables check:');
Object.keys(process.env).forEach(key => {
  if (key.toLowerCase().includes('services') || key.toLowerCase().includes('authcheck')) {
    console.log(`  ${key}: ${process.env[key]}`);
  }
});
console.log('Backend target proxy configured to:', backendTarget);

export default defineConfig({
  plugins: [
    react(),
    tailwindcss()
  ],
  define: {
    'process.env.API_AUTH_CHECK_TENANT_CODE': JSON.stringify(process.env.API_AUTH_CHECK_TENANT_CODE || ''),
  },
  resolve: {
    alias: {
      "@/src": path.resolve(__dirname, "./src"),
      "@": path.resolve(__dirname, "./src"),
    },
  },
  server: {
    port: parseInt(process.env.PORT || '3000'),
    proxy: {
      '/api': {
        target: backendTarget,
        changeOrigin: true,
        secure: false,
      }
    }
  }
})
