import { apiRequest } from './apiClient';
import type { CreateTransactionRequest, FinancialTransaction } from '../types/api';

export const transactionService = {
  list() {
    return apiRequest<FinancialTransaction[]>('/transactions');
  },

  create(request: CreateTransactionRequest) {
    return apiRequest<FinancialTransaction>('/transactions', {
      method: 'POST',
      body: JSON.stringify(request)
    });
  }
};
