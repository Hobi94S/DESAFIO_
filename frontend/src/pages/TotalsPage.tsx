import { useCallback } from 'react';
import { EmptyState } from '../components/EmptyState';
import { StatusMessage } from '../components/StatusMessage';
import { useAsyncData } from '../hooks/useAsyncData';
import { totalsService } from '../services/totalsService';
import { balanceTone } from '../utils/balance';
import { formatCurrency } from '../utils/currency';

export function TotalsPage() {
  const loadReport = useCallback(() => totalsService.getReport(), []);
  const { data: report, error, loading, reload } = useAsyncData(loadReport);

  return (
    <section className="single-column">
      <div className="data-panel">
        <div className="section-heading row">
          <div>
            <h2>Relatório de totais</h2>
            <p>{report?.people.length ?? 0} pessoas</p>
          </div>
          <button className="button ghost" type="button" onClick={reload} disabled={loading}>
            Atualizar
          </button>
        </div>

        {error && <StatusMessage tone="error">{error}</StatusMessage>}

        {loading ? (
          <StatusMessage tone="info">Carregando totais...</StatusMessage>
        ) : report && report.people.length === 0 ? (
          <EmptyState title="Nenhum total disponível" message="As pessoas aparecem aqui mesmo antes de terem transações." />
        ) : report ? (
          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>ID da pessoa</th>
                  <th>Pessoa</th>
                  <th className="money-column">Receitas</th>
                  <th className="money-column">Despesas</th>
                  <th className="money-column">Saldo</th>
                </tr>
              </thead>
              <tbody>
                {report.people.map(person => (
                  <tr key={person.personId}>
                    <td>{person.personId}</td>
                    <td>{person.personName}</td>
                    <td className="money-column income">{formatCurrency(person.totalIncome)}</td>
                    <td className="money-column expense">{formatCurrency(person.totalExpenses)}</td>
                    <td className={`money-column balance ${balanceTone(person.balance)}`}>
                      {formatCurrency(person.balance)}
                    </td>
                  </tr>
                ))}
              </tbody>
              <tfoot>
                <tr>
                  <th scope="row" colSpan={2}>
                    Totais gerais
                  </th>
                  <td className="money-column income">{formatCurrency(report.overallIncome)}</td>
                  <td className="money-column expense">{formatCurrency(report.overallExpenses)}</td>
                  <td className={`money-column balance ${balanceTone(report.overallBalance)}`}>
                    {formatCurrency(report.overallBalance)}
                  </td>
                </tr>
              </tfoot>
            </table>
          </div>
        ) : null}
      </div>
    </section>
  );
}
