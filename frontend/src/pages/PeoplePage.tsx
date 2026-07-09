import { FormEvent, useCallback, useEffect, useState } from 'react';
import { ConfirmDialog } from '../components/ConfirmDialog';
import { EmptyState } from '../components/EmptyState';
import { StatusMessage } from '../components/StatusMessage';
import { peopleService } from '../services/peopleService';
import type { Person } from '../types/api';
import { getErrorMessage, getFieldErrors } from '../utils/apiErrors';

type PersonFormErrors = Partial<Record<'name' | 'age', string>>;

export function PeoplePage() {
  const [people, setPeople] = useState<Person[]>([]);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [deleting, setDeleting] = useState(false);
  const [selectedPerson, setSelectedPerson] = useState<Person | null>(null);
  const [form, setForm] = useState({ name: '', age: '' });
  const [formErrors, setFormErrors] = useState<PersonFormErrors>({});
  const [feedback, setFeedback] = useState<{ tone: 'success' | 'error' | 'info'; message: string } | null>(null);

  const loadPeople = useCallback(async () => {
    setLoading(true);
    setFeedback(null);

    try {
      setPeople(await peopleService.list());
    } catch (error) {
      setFeedback({ tone: 'error', message: getErrorMessage(error) });
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    void loadPeople();
  }, [loadPeople]);

  function validateForm(): PersonFormErrors {
    const errors: PersonFormErrors = {};
    const parsedAge = Number(form.age);

    if (!form.name.trim()) {
      errors.name = 'O nome é obrigatório.';
    }

    if (form.age === '') {
      errors.age = 'A idade é obrigatória.';
    } else if (!Number.isInteger(parsedAge)) {
      errors.age = 'A idade deve ser um número inteiro.';
    } else if (parsedAge < 0) {
      errors.age = 'A idade não pode ser negativa.';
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
      const created = await peopleService.create({
        name: form.name.trim(),
        age: Number(form.age)
      });

      setPeople(current => [...current, created].sort((a, b) => a.name.localeCompare(b.name)));
      setForm({ name: '', age: '' });
      setFeedback({ tone: 'success', message: 'Pessoa criada com sucesso.' });
    } catch (error) {
      setFormErrors(getFieldErrors(error));
      setFeedback({ tone: 'error', message: getErrorMessage(error) });
    } finally {
      setSaving(false);
    }
  }

  async function handleDelete() {
    if (!selectedPerson) {
      return;
    }

    setDeleting(true);
    setFeedback(null);

    try {
      await peopleService.remove(selectedPerson.id);
      setPeople(current => current.filter(person => person.id !== selectedPerson.id));
      setFeedback({ tone: 'success', message: 'Pessoa excluída com sucesso.' });
      setSelectedPerson(null);
    } catch (error) {
      setFeedback({ tone: 'error', message: getErrorMessage(error) });
    } finally {
      setDeleting(false);
    }
  }

  return (
    <section className="page-grid">
      <div className="form-panel">
        <div className="section-heading">
          <h2>Pessoas</h2>
          <p>Cadastre cada morador da casa.</p>
        </div>

        <form className="stacked-form" onSubmit={handleSubmit} noValidate>
          <label>
            <span>Nome</span>
            <input
              value={form.name}
              onChange={event => setForm(current => ({ ...current, name: event.target.value }))}
              aria-invalid={Boolean(formErrors.name)}
              aria-describedby={formErrors.name ? 'person-name-error' : undefined}
              autoComplete="name"
            />
            {formErrors.name && <small id="person-name-error">{formErrors.name}</small>}
          </label>

          <label>
            <span>Idade</span>
            <input
              type="number"
              min="0"
              step="1"
              value={form.age}
              onChange={event => setForm(current => ({ ...current, age: event.target.value }))}
              aria-invalid={Boolean(formErrors.age)}
              aria-describedby={formErrors.age ? 'person-age-error' : undefined}
            />
            {formErrors.age && <small id="person-age-error">{formErrors.age}</small>}
          </label>

          <button className="button primary" type="submit" disabled={saving}>
            {saving ? 'Salvando...' : 'Criar pessoa'}
          </button>
        </form>

        {feedback && <StatusMessage tone={feedback.tone}>{feedback.message}</StatusMessage>}
      </div>

      <div className="data-panel">
        <div className="section-heading row">
          <div>
            <h2>Pessoas cadastradas</h2>
            <p>{people.length} no total</p>
          </div>
          <button className="button ghost" type="button" onClick={loadPeople} disabled={loading}>
            Atualizar
          </button>
        </div>

        {loading ? (
          <StatusMessage tone="info">Carregando pessoas...</StatusMessage>
        ) : people.length === 0 ? (
          <EmptyState title="Nenhuma pessoa cadastrada" message="Crie uma pessoa para começar a registrar transações." />
        ) : (
          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>ID</th>
                  <th>Nome</th>
                  <th>Idade</th>
                  <th className="actions-column">Ações</th>
                </tr>
              </thead>
              <tbody>
                {people.map(person => (
                  <tr key={person.id}>
                    <td>{person.id}</td>
                    <td>{person.name}</td>
                    <td>{person.age}</td>
                    <td className="actions-column">
                      <button className="button danger subtle" type="button" onClick={() => setSelectedPerson(person)}>
                        Excluir
                      </button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>

      <ConfirmDialog
        open={Boolean(selectedPerson)}
        title="Excluir pessoa"
        message={`Excluir ${selectedPerson?.name ?? 'esta pessoa'} também excluirá todas as transações associadas a ela.`}
        confirmLabel="Excluir pessoa"
        busy={deleting}
        onCancel={() => setSelectedPerson(null)}
        onConfirm={handleDelete}
      />
    </section>
  );
}
