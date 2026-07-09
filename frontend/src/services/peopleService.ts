import { apiRequest } from './apiClient';
import type { CreatePersonRequest, Person } from '../types/api';

export const peopleService = {
  list() {
    return apiRequest<Person[]>('/people');
  },

  create(request: CreatePersonRequest) {
    return apiRequest<Person>('/people', {
      method: 'POST',
      body: JSON.stringify(request)
    });
  },

  remove(id: number) {
    return apiRequest<void>(`/people/${id}`, {
      method: 'DELETE'
    });
  }
};
