export interface Person {
  id: number;
  name: string;
  age: number;
}

export interface CreatePersonRequest {
  name: string;
  age: number;
}

export type TransactionType = 'Expense' | 'Income';

export interface FinancialTransaction {
  id: number;
  description: string;
  amount: number;
  type: TransactionType;
  personId: number;
  personName: string;
}

export interface CreateTransactionRequest {
  description: string;
  amount: number;
  type: TransactionType;
  personId: number;
}

export interface PersonTotals {
  personId: number;
  personName: string;
  totalIncome: number;
  totalExpenses: number;
  balance: number;
}

export interface TotalsReport {
  people: PersonTotals[];
  overallIncome: number;
  overallExpenses: number;
  overallBalance: number;
}

export interface ApiErrorResponse {
  status: number;
  title: string;
  message: string;
  errors: Record<string, string[]>;
}
