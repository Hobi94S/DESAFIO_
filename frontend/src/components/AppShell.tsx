import { NavLink } from 'react-router-dom';
import type { ReactNode } from 'react';

interface AppShellProps {
  children: ReactNode;
}

export function AppShell({ children }: AppShellProps) {
  return (
    <div className="app-shell">
      <header className="topbar">
        <div>
          <p className="eyebrow">Finanças domésticas</p>
          <h1>Gerenciador de Despesas Domésticas</h1>
        </div>
        <nav className="main-nav" aria-label="Navegação principal">
          <NavLink to="/people">Pessoas</NavLink>
          <NavLink to="/transactions">Transações</NavLink>
          <NavLink to="/totals">Totais</NavLink>
        </nav>
      </header>
      <main className="content">{children}</main>
    </div>
  );
}
