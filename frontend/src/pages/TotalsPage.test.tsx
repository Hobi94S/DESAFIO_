import { render, screen, within } from '@testing-library/react';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { TotalsPage } from './TotalsPage';
import { totalsService } from '../services/totalsService';

vi.mock('../services/totalsService', () => ({
  totalsService: {
    getReport: vi.fn()
  }
}));

describe('TotalsPage', () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  it('renders deterministic individual and overall totals', async () => {
    vi.mocked(totalsService.getReport).mockResolvedValue({
      people: [
        { personId: 1, personName: 'Adult A', totalIncome: 1500.5, totalExpenses: 300.25, balance: 1200.25 },
        { personId: 2, personName: 'Adult B', totalIncome: 800, totalExpenses: 950, balance: -150 },
        { personId: 3, personName: 'Minor C', totalIncome: 0, totalExpenses: 100, balance: -100 },
        { personId: 4, personName: 'Person D', totalIncome: 0, totalExpenses: 0, balance: 0 }
      ],
      overallIncome: 2300.5,
      overallExpenses: 1350.25,
      overallBalance: 950.25
    });

    render(<TotalsPage />);

    expect(await screen.findByText('Adult A')).toBeInTheDocument();
    expect(screen.getByText('Adult B')).toBeInTheDocument();
    expect(screen.getByText('Minor C')).toBeInTheDocument();
    expect(screen.getByText('Person D')).toBeInTheDocument();
    expect(screen.getByText('R$ 1.500,50')).toBeInTheDocument();
    expect(screen.getByText('-R$ 150,00')).toHaveClass('negative');
    const personDRow = screen.getByText('Person D').closest('tr');
    expect(within(personDRow!).getAllByText('R$ 0,00')[2]).toHaveClass('zero');
    expect(screen.getByText('R$ 950,25')).toBeInTheDocument();
  });

  it('renders loading, empty, and error states', async () => {
    let resolveReport: (value: Awaited<ReturnType<typeof totalsService.getReport>>) => void = () => undefined;
    vi.mocked(totalsService.getReport).mockReturnValueOnce(
      new Promise(resolve => {
        resolveReport = resolve;
      })
    );
    const { unmount } = render(<TotalsPage />);
    expect(screen.getByText('Carregando totais...')).toBeInTheDocument();

    resolveReport({ people: [], overallIncome: 0, overallExpenses: 0, overallBalance: 0 });
    expect(await screen.findByText('Nenhum total disponível')).toBeInTheDocument();

    unmount();
    vi.mocked(totalsService.getReport).mockRejectedValueOnce(new Error('Falha ao carregar totais.'));
    render(<TotalsPage />);
    expect(await screen.findByText('Falha ao carregar totais.')).toBeInTheDocument();
  });
});
