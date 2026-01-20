import { Routes, Route, NavLink } from 'react-router-dom'
import { HomePage } from './pages/HomePage'
import { QuotesListPage } from './pages/QuotesListPage'
import { QuoteDetailPage } from './pages/QuoteDetailPage'
import { CreateQuotePage } from './pages/CreateQuotePage'

export function App() {
  return (
    <div className="app-container">
      <header className="app-header">
        <h1>Daily Mood Quotes</h1>
        <p className="subtitle">Få ett quote baserat på hur du känner idag</p>
        <nav className="nav">
          <NavLink to="/" end className={({ isActive }) => (isActive ? 'nav-link active' : 'nav-link')}>
            Hem
          </NavLink>
          <NavLink to="/quotes" className={({ isActive }) => (isActive ? 'nav-link active' : 'nav-link')}>
            Alla quotes
          </NavLink>
          <NavLink to="/quotes/create" className={({ isActive }) => (isActive ? 'nav-link active' : 'nav-link')}>
            Skapa quote
          </NavLink>
        </nav>
      </header>

      <main className="app-main">
        <Routes>
          <Route path="/" element={<HomePage />} />
          <Route path="/quotes" element={<QuotesListPage />} />
          <Route path="/quotes/create" element={<CreateQuotePage />} />
          <Route path="/quotes/:id" element={<QuoteDetailPage />} />
        </Routes>
      </main>

      <footer className="app-footer">
        <small>Byggd med React &amp; .NET API – Mood-based Quotes App</small>
      </footer>
    </div>
  )
}

