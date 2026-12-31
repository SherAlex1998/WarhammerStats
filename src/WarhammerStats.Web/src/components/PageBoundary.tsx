import { useQueryErrorResetBoundary } from '@tanstack/react-query'
import { Component, type ReactNode, Suspense } from 'react'
import { useLocation } from 'react-router'

// Shows a page only when its data is here. A page that needs no data from the API does not wait.
export function PageBoundary({ children }: { children: ReactNode }) {
  const { reset } = useQueryErrorResetBoundary()
  const { pathname } = useLocation()
  return (
    <ErrorBoundary pathname={pathname} onRetry={reset}>
      <Suspense fallback={<Loading />}>{children}</Suspense>
    </ErrorBoundary>
  )
}

function Loading() {
  return (
    <p role="status" className="page py-16 text-muted">
      Загрузка…
    </p>
  )
}

type ErrorBoundaryProps = { children: ReactNode; pathname: string; onRetry: () => void }

class ErrorBoundary extends Component<ErrorBoundaryProps, { hasError: boolean }> {
  state = { hasError: false }

  static getDerivedStateFromError() {
    return { hasError: true }
  }

  // Another page may not need the data that has failed to load.
  componentDidUpdate(previous: ErrorBoundaryProps) {
    if (this.state.hasError && previous.pathname !== this.props.pathname) this.retry()
  }

  retry = () => {
    this.props.onRetry()
    this.setState({ hasError: false })
  }

  render() {
    if (!this.state.hasError) return this.props.children
    return (
      <div role="alert" className="page py-16">
        <h1 className="text-5xl">Не удалось открыть страницу</h1>
        <p className="mt-4 text-muted">Проверьте связь и попробуйте ещё раз.</p>
        <button type="button" onClick={this.retry} className="button-quiet mt-6">
          Попробовать ещё раз
        </button>
      </div>
    )
  }
}
