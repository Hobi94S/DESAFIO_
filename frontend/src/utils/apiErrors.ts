import { ApiClientError } from '../services/apiClient';

export function getErrorMessage(error: unknown): string {
  if (error instanceof ApiClientError) {
    return error.response?.message ?? error.message;
  }

  if (error instanceof Error) {
    return error.message;
  }

  return 'Ocorreu um erro inesperado.';
}

export function getFieldErrors(error: unknown): Record<string, string> {
  if (!(error instanceof ApiClientError) || !error.response?.errors) {
    return {};
  }

  return Object.entries(error.response.errors).reduce<Record<string, string>>((fields, [key, messages]) => {
    fields[key] = messages[0] ?? 'Valor inválido.';
    return fields;
  }, {});
}
