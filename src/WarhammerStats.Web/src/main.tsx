import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import { BrowserRouter } from 'react-router'
import { referenceDataQuery } from './api/referenceData'
import { App } from './App'
import './index.css'

// Three attempts, the default, would keep a person waiting for about 20 seconds before the error shows up.
const queryClient = new QueryClient({ defaultOptions: { queries: { retry: 1 } } })

// Almost every page needs these lists, so they load before the page asks for them.
void queryClient.prefetchQuery(referenceDataQuery)

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <QueryClientProvider client={queryClient}>
      <BrowserRouter>
        <App />
      </BrowserRouter>
    </QueryClientProvider>
  </StrictMode>,
)
