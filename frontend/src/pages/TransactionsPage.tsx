import { FormEvent, useCallback, useEffect, useMemo, useState } from 'react';
import { EmptyState } from '../components/EmptyState';
import { StatusMessage } from '../components/StatusMessage';
import { peopleService } from '../services/peopleService';
import { transactionService } from '../services/transactionService';
import type { FinancialTransaction, Person, TransactionType } from '../types/api';
import { getErrorMessage, getFieldErrors } from '../utils/apiErrors';
import { formatCurrency } from '../utils/currency';

type TransactionFormErrors = Partial<Record<'description' | 'amount' | 'type' | 'personId', string>>;

const transactionTypeLabels: Record<TransactionType, string> = {
  Expense: 'Despesa',
  Income: 'Receita'
};

export function TransactionsPage() {
  const [people, setPeople] = useState<Person[]>([]);
  const [transactions, setTransactions] = useState<FinancialTransaction[]>([]);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [form, setForm] = useState({
    description: '',
    amount: '',
    type: 'Expense' as TransactionType,
    personId: ''
  });
  const [formErrors, setFormErrors] = useState<TransactionFormErrors>({});
  const [feedback, setFeedback] = useState<{ tone: 'success' | 'error' | 'info'; message: string } | null>(null);

  const selectedPerson = useMemo(
    () => people.find(person => String(person.id) === form.personId),
    [form.personId, people]
  );
  const selectedPersonIsMinor = Boolean(selectedPerson && selectedPerson.age < 18);

  const loadData = useCallback(async () => {
    setLoading(true);
    setFeedback(null);

    try {
      const [peopleResult, transactionResult] = await Promise.all([
        peopleService.list(),
        transactionService.list()
      ]);

      setPeople(peopleResult);
      setTransactions(transactionResult);
    } catch (error) {
      setFeedback({ tone: 'error', message: getErrorMessage(error) });
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    void loadData();
  }, [loadData]);

  useEffect(() => {
    if (selectedPersonIsMinor && form.type === 'Income') {
      setForm(current => ({ ...current, type: 'Expense' }));
    }
  }, [form.type, selectedPersonIsMinor]);

  function validateForm(): TransactionFormErrors {
    const errors: TransactionFormErrors = {};
    const amount = Number(form.amount);

    if (!form.description.trim()) {
      errors.description = 'A descrição é obrigatória.';
    }

    if (form.amount === '') {
      errors.amount = 'O valor é obrigatório.';
    } else if (!Number.isFinite(amount) || amount <= 0) {
      errors.amount = 'O valor deve ser maior que zero.';
    }

    if (!form.personId) {
      errors.personId = 'A pessoa é obrigatória.';
    }

    if (selectedPersonIsMinor && form.type === 'Income') {
      errors.type = 'Pessoas menores de 18 anos só podem registrar despesas.';
    }

    return errors;
  }

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const errors = validateForm();
    setFormErrors(errors);

    if (Object.keys(errors).length > 0) {
      return;
    }

    setSaving(true);
    setFeedback(null);

    try {
      const created = await transactionService.create({
        description: form.description.trim(),
        amount: Number(form.amount),
        type: form.type,
        personId: Number(form.personId)
      });

      setTransactions(current => [created, ...current]);
      setForm(current => ({
        description: '',
        amount: '',
        type: selectedPersonIsMinor ? 'Expense' : current.type,
        personId: current.personId
      }));
      setFeedback({ tone: 'success', message: 'Transação criada com sucesso.' });
    } catch (error) {
      setFormErrors(getFieldErrors(error));
      setFeedback({ tone: 'error', message: getErrorMessage(error) });
    } finally {
      setSaving(false);
    }
  }

  return (
    <section className="page-grid">
      <div className="form-panel">
        <div className="section-heading">
          <h2>Transações</h2>
          <p>Registre receitas e despesas da casa.</p>
        </div>

        <form className="stacked-form" onSubmit={handleSubmit} noValidate>
          <label>
            <span>Descrição</span>
            <input
              value={form.description}
              onChange={event => setForm(current => ({ ...current, description: event.target.value }))}
              aria-invalid={Boolean(formErrors.description)}
              aria-describedby={formErrors.description ? 'transaction-description-error' : undefined}
            />
            {formErrors.description && <small id="transaction-description-error">{formErrors.description}</small>}
          </label>

          <label>
            <span>Valor</span>
            <input
              type="number"
              min="0.01"
              step="0.01"
              value={form.amount}
              onChange={event => setForm(current => ({ ...current, amount: event.target.value }))}
              aria-invalid={Boolean(formErrors.amount)}
              aria-describedby={formErrors.amount ? 'transaction-amount-error' : undefined}
            />
            {formErrors.amount && <small id="transaction-amount-error">{formErrors.amount}</small>}
          </label>

          <label>
            <span>Pessoa</span>
            <select
              value={form.personId}
              onChange={event => setForm(current => ({ ...current, personId: event.target.value }))}
              aria-invalid={Boolean(formErrors.personId)}
              aria-describedby={formErrors.personId ? 'transaction-person-error' : undefined}
            >
              <option value="">Selecione uma pessoa</option>
              {people.map(person => (
                <option key={person.id} value={person.id}>
                  {person.name} ({person.age})
                </option>
              ))}
            </select>
            {formErrors.personId && <small id="transaction-person-error">{formErrors.personId}</small>}
          </label>

          <fieldset className="segmented-field" aria-describedby={formErrors.type ? 'transaction-type-error' : undefined}>
            <legend>Tipo</legend>
            <label>
              <input
                type="radio"
                name="transactionType"
                value="Expense"
                checked={form.type === 'Expense'}
                onChange={() => setForm(current => ({ ...current, type: 'Expense' }))}
              />
              <span>{transactionTypeLabels.Expense}</span>
            </label>
            <label aria-disabled={selectedPersonIsMinor}>
              <input
                type="radio"
                name="transactionType"
                value="Income"
                checked={form.type === 'Income'}
                disabled={selectedPersonIsMinor}
                onChange={() => setForm(current => ({ ...current, type: 'Income' }))}
              />
              <span>{transactionTypeLabels.Income}</span>
            </label>
          </fieldset>

          {selectedPersonIsMinor && (
            <StatusMessage tone="info">Menores de idade só podem registrar transações de despesa.</StatusMessage>
          )}
          {formErrors.type && <small id="transaction-type-error">{formErrors.type}</small>}

          <button className="button primary" type="submit" disabled={saving || people.length === 0}>
            {saving ? 'Salvando...' : 'Criar transação'}
          </button>
        </form>

        {feedback && <StatusMessage tone={feedback.tone}>{feedback.message}</StatusMessage>}
      </div>

      <div className="data-panel">
        <div className="section-heading row">
          <div>
            <h2>Lista de transações</h2>
            <p>{transactions.length} no total</p>
          </div>
          <button className="button ghost" type="button" onClick={loadData} disabled={loading}>
            Atualizar
          </button>
        </div>

        {loading ? (
          <StatusMessage tone="info">Carregando transações...</StatusMessage>
        ) : transactions.length === 0 ? (
          <EmptyState title="Nenhuma transação cadastrada" message="Crie uma transação depois de cadastrar uma pessoa." />
        ) : (
          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>Descrição</th>
                  <th>Pessoa</th>
                  <th>Tipo</th>
                  <th className="money-column">Valor</th>
                </tr>
              </thead>
              <tbody>
                {transactions.map(transaction => (
                  <tr key={transaction.id}>
                    <td>{transaction.description}</td>
                    <td>{transaction.personName}</td>
                    <td>
                      <span className={`pill ${transaction.type.toLowerCase()}`}>
                        {transactionTypeLabels[transaction.type]}
                      </span>
                    </td>
                    <td className={`money-column ${transaction.type.toLowerCase()}`}>
                      {formatCurrency(transaction.amount)}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>
    </section>
  );
}
