import { Navigate, Route, Routes } from 'react-router-dom';
import { AppShell } from './components/AppShell';
import { PeoplePage } from './pages/PeoplePage';
import { TotalsPage } from './pages/TotalsPage';
import { TransactionsPage } from './pages/TransactionsPage';

export default function App() {
  return (
    <AppShell>
      <Routes>
        <Route path="/" element={<Navigate to="/people" replace />} />
        <Route path="/people" element={<PeoplePage />} />
        <Route path="/transactions" element={<TransactionsPage />} />
        <Route path="/totals" element={<TotalsPage />} />
      </Routes>
    </AppShell>
  );
}
