import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { TransactionsPage } from './TransactionsPage';
import { ApiClientError } from '../services/apiClient';
import { peopleService } from '../services/peopleService';
import { transactionService } from '../services/transactionService';

vi.mock('../services/peopleService', () => ({
  peopleService: {
    list: vi.fn()
  }
}));

vi.mock('../services/transactionService', () => ({
  transactionService: {
    list: vi.fn(),
    create: vi.fn()
  }
}));

describe('TransactionsPage', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    vi.mocked(peopleService.list).mockResolvedValue([
      { id: 1, name: 'Lia', age: 16 },
      { id: 2, name: 'Ana', age: 34 }
    ]);
    vi.mocked(transactionService.list).mockResolvedValue([
      { id: 1, description: 'Groceries', amount: 25.5, type: 'Expense', personId: 2, personName: 'Ana' }
    ]);
    vi.mocked(transactionService.create).mockResolvedValue({
      id: 99,
      description: 'Salary',
      amount: 1500.5,
      type: 'Income',
      personId: 2,
      personName: 'Ana'
    });
  });

  it('disables income when a minor is selected', async () => {
    const user = userEvent.setup();
    render(<TransactionsPage />);

    await user.selectOptions(await screen.findByLabelText('Pessoa'), '1');

    expect(screen.getByRole('radio', { name: 'Receita' })).toBeDisabled();
    expect(screen.getByText('Menores de idade só podem registrar transações de despesa.')).toBeInTheDocument();
  });

  it('loads people, formats transactions, and creates adult income and expense transactions', async () => {
    const user = userEvent.setup();
    vi.mocked(transactionService.create)
      .mockResolvedValueOnce({
        id: 99,
        description: 'Salary',
        amount: 1500.5,
        type: 'Income',
        personId: 2,
        personName: 'Ana'
      })
      .mockResolvedValueOnce({
        id: 100,
        description: 'Rent',
        amount: 800,
        type: 'Expense',
        personId: 2,
        personName: 'Ana'
      });
    render(<TransactionsPage />);

    expect(await screen.findByText('Groceries')).toBeInTheDocument();
    expect(screen.getByText('R$ 25,50')).toBeInTheDocument();

    await user.type(screen.getByLabelText('Descrição'), 'Salary');
    await user.type(screen.getByLabelText('Valor'), '1500.50');
    await user.selectOptions(screen.getByLabelText('Pessoa'), '2');
    await user.click(screen.getByRole('radio', { name: 'Receita' }));
    await user.click(screen.getByRole('button', { name: 'Criar transação' }));

    expect(transactionService.create).toHaveBeenCalledWith({
      description: 'Salary',
      amount: 1500.5,
      type: 'Income',
      personId: 2
    });
    expect(await screen.findByText('Transação criada com sucesso.')).toBeInTheDocument();

    await user.clear(screen.getByLabelText('Descrição'));
    await user.clear(screen.getByLabelText('Valor'));
    await user.type(screen.getByLabelText('Descrição'), 'Rent');
    await user.type(screen.getByLabelText('Valor'), '800');
    await user.click(screen.getByRole('radio', { name: 'Despesa' }));
    await user.click(screen.getByRole('button', { name: 'Criar transação' }));

    expect(transactionService.create).toHaveBeenLastCalledWith({
      description: 'Rent',
      amount: 800,
      type: 'Expense',
      personId: 2
    });
  });

  it('displays backend validation errors', async () => {
    const user = userEvent.setup();
    vi.mocked(transactionService.create).mockRejectedValue(
      new ApiClientError('Não foi possível criar a transação.', 400, {
        status: 400,
        title: 'Erro de validação',
        message: 'Não foi possível criar a transação.',
        errors: { amount: ['O valor deve possuir no máximo duas casas decimais.'] }
      })
    );
    render(<TransactionsPage />);

    await screen.findByText('Groceries');
    await user.type(screen.getByLabelText('Descrição'), 'Inválido');
    await user.type(screen.getByLabelText('Valor'), '10.999');
    await user.selectOptions(screen.getByLabelText('Pessoa'), '2');
    await user.click(screen.getByRole('button', { name: 'Criar transação' }));

    expect(await screen.findByText('Não foi possível criar a transação.')).toBeInTheDocument();
    expect(screen.getByText('O valor deve possuir no máximo duas casas decimais.')).toBeInTheDocument();
  });
});
