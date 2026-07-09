import { render, screen, waitFor, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { PeoplePage } from './PeoplePage';
import { ApiClientError } from '../services/apiClient';
import { peopleService } from '../services/peopleService';

vi.mock('../services/peopleService', () => ({
  peopleService: {
    list: vi.fn(),
    create: vi.fn(),
    remove: vi.fn()
  }
}));

describe('PeoplePage', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    vi.mocked(peopleService.list).mockResolvedValue([{ id: 1, name: 'Ana', age: 34 }]);
    vi.mocked(peopleService.create).mockResolvedValue({ id: 2, name: 'Bruno', age: 12 });
    vi.mocked(peopleService.remove).mockResolvedValue(undefined);
  });

  it('renders the people list and creates a valid person', async () => {
    const user = userEvent.setup();
    render(<PeoplePage />);

    expect(await screen.findByText('Ana')).toBeInTheDocument();

    await user.type(screen.getByLabelText('Nome'), 'Bruno');
    await user.type(screen.getByLabelText('Idade'), '12');
    await user.click(screen.getByRole('button', { name: 'Criar pessoa' }));

    expect(peopleService.create).toHaveBeenCalledWith({ name: 'Bruno', age: 12 });
    expect(await screen.findByText('Pessoa criada com sucesso.')).toBeInTheDocument();
    expect(screen.getByText('Bruno')).toBeInTheDocument();
  });

  it('shows backend validation errors', async () => {
    const user = userEvent.setup();
    vi.mocked(peopleService.create).mockRejectedValue(
      new ApiClientError('Não foi possível criar a pessoa.', 400, {
        status: 400,
        title: 'Erro de validação',
        message: 'Não foi possível criar a pessoa.',
        errors: { name: ['O nome é obrigatório.'] }
      })
    );
    render(<PeoplePage />);

    await screen.findByText('Ana');
    await user.type(screen.getByLabelText('Nome'), 'Inválido');
    await user.type(screen.getByLabelText('Idade'), '20');
    await user.click(screen.getByRole('button', { name: 'Criar pessoa' }));

    expect(await screen.findByText('Não foi possível criar a pessoa.')).toBeInTheDocument();
    expect(screen.getByText('O nome é obrigatório.')).toBeInTheDocument();
  });

  it('opens delete confirmation, explains cascade deletion, and confirms deletion', async () => {
    const user = userEvent.setup();
    render(<PeoplePage />);

    await screen.findByText('Ana');
    await user.click(screen.getByRole('button', { name: 'Excluir' }));

    const dialog = screen.getByRole('dialog', { name: 'Excluir pessoa' });
    expect(within(dialog).getByText(/também excluirá todas as transações associadas/i)).toBeInTheDocument();

    await user.click(within(dialog).getByRole('button', { name: 'Excluir pessoa' }));

    expect(peopleService.remove).toHaveBeenCalledWith(1);
    expect(await screen.findByText('Pessoa excluída com sucesso.')).toBeInTheDocument();
  });

  it('handles deletion failure', async () => {
    const user = userEvent.setup();
    vi.mocked(peopleService.remove).mockRejectedValue(new ApiClientError('Falha ao excluir.', 500));
    render(<PeoplePage />);

    await screen.findByText('Ana');
    await user.click(screen.getByRole('button', { name: 'Excluir' }));
    await user.click(screen.getByRole('button', { name: 'Excluir pessoa' }));

    expect(await screen.findByText('Falha ao excluir.')).toBeInTheDocument();
  });

  it('prevents duplicate submission while a create request is in progress', async () => {
    const user = userEvent.setup();
    let resolveCreate: (value: { id: number; name: string; age: number }) => void = () => undefined;
    vi.mocked(peopleService.create).mockReturnValue(
      new Promise(resolve => {
        resolveCreate = resolve;
      })
    );
    render(<PeoplePage />);

    await screen.findByText('Ana');
    await user.type(screen.getByLabelText('Nome'), 'Carlos');
    await user.type(screen.getByLabelText('Idade'), '30');
    await user.click(screen.getByRole('button', { name: 'Criar pessoa' }));

    expect(screen.getByRole('button', { name: 'Salvando...' })).toBeDisabled();
    expect(peopleService.create).toHaveBeenCalledTimes(1);

    resolveCreate({ id: 3, name: 'Carlos', age: 30 });
    await waitFor(() => expect(screen.getByRole('button', { name: 'Criar pessoa' })).toBeEnabled());
  });
});
