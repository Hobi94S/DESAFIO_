import { apiRequest } from './apiClient';
import type { TotalsReport } from '../types/api';

export const totalsService = {
  getReport() {
    return apiRequest<TotalsReport>('/totals');
  }
};
