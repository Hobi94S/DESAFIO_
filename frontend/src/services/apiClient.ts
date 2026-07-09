import type { ApiErrorResponse } from '../types/api';

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5000/api';

export class ApiClientError extends Error {
  constructor(
    message: string,
    public readonly status: number,
    public readonly response?: ApiErrorResponse
  ) {
    super(message);
    this.name = 'ApiClientError';
  }
}

async function parseJson<T>(response: Response): Promise<T | undefined> {
  if (response.status === 204) {
    return undefined;
  }

  const text = await response.text();
  return text ? (JSON.parse(text) as T) : undefined;
}

export async function apiRequest<T>(path: string, init: RequestInit = {}): Promise<T> {
  const headers = new Headers(init.headers);
  headers.set('Accept', 'application/json');

  if (init.body && !headers.has('Content-Type')) {
    headers.set('Content-Type', 'application/json');
  }

  let response: Response;

  try {
    response = await fetch(`${API_BASE_URL}${path}`, {
      ...init,
      headers
    });
  } catch (error) {
    throw new ApiClientError(
      `Não foi possível conectar à API do backend em ${API_BASE_URL}. Verifique se o backend está em execução.`,
      0
    );
  }

  if (!response.ok) {
    const errorBody = await parseJson<ApiErrorResponse>(response);
    throw new ApiClientError(
      errorBody?.message ?? 'Não foi possível concluir a requisição.',
      response.status,
      errorBody
    );
  }

  return (await parseJson<T>(response)) as T;
}
