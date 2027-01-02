import { QueryClientProvider } from '@tanstack/react-query'
import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import { BrowserRouter } from 'react-router'
import { gameDaysQuery, tablesQuery } from './api/club'
import { queryClient } from './api/queryClient'
import { referenceDataQuery } from './api/referenceData'
import { App } from './App'
import { accountQuery } from './auth/session'
import './index.css'

// Almost every page needs these lists, so they load at once, before the page asks for them one by one.
void queryClient.prefetchQuery(accountQuery)
void queryClient.prefetchQuery(referenceDataQuery)
void queryClient.prefetchQuery(gameDaysQuery)
void queryClient.prefetchQuery(tablesQuery)

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <QueryClientProvider client={queryClient}>
      <BrowserRouter>
        <App />
      </BrowserRouter>
    </QueryClientProvider>
  </StrictMode>,
)
