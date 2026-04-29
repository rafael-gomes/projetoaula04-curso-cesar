export const TipoDespesa = {
  Transporte: 1,
  Alimentacao: 2
} as const;

export type TipoDespesaType = typeof TipoDespesa[keyof typeof TipoDespesa];

export interface DespesaRequest {
  nomeFuncionario: string;
  tipo: TipoDespesaType;
  valor: number;
}

export interface DespesaResponse {
  id: number;
  nomeFuncionario: string;
  tipo: TipoDespesaType;
  valor: number;
  status: 'APROVADO' | 'RECUSADO';
  dataCriacao: string;
}

export interface ApiError {
  type: string;
  title: string;
  status: number;
  detail: string;
  instance: string;
}