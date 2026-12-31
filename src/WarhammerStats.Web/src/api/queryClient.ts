import { QueryClient } from '@tanstack/react-query'

// Three attempts, the default, would keep a person waiting for about 20 seconds before the error shows up.
export const queryClient = new QueryClient({ defaultOptions: { queries: { retry: 1 } } })
