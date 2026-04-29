import axios, { AxiosError } from 'axios';
import type { DespesaRequest, DespesaResponse } from '../types';

const api = axios.create({
  baseURL: 'https://localhost:7285/api',
  headers: {
    'Content-Type': 'application/json',
  },
});

export const cadastrarDespesa = async (data: DespesaRequest): Promise<DespesaResponse> => {
  const response = await api.post<DespesaResponse>('/despesas', data);
  return response.data;
};

export const getErrorMessage = (error: unknown): string => {
  if (error instanceof AxiosError && error.response?.data) {
    const data = error.response.data;
    if (data.detail) {
      return data.detail;
    }
  }
  return 'Ocorreu um erro ao tentar registrar a despesa. Tente novamente.';
};

export default api;