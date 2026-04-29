import React from 'react';
import { TipoDespesa, type DespesaResponse } from '../types';

interface ResultadoCardProps {
  despesa: DespesaResponse;
}

export const ResultadoCard: React.FC<ResultadoCardProps> = ({ despesa }) => {
  const isAprovado = despesa.status === 'APROVADO';

  const bgColor = isAprovado ? 'bg-green-50 border-green-500' : 'bg-red-50 border-red-500';
  const textColor = isAprovado ? 'text-green-800' : 'text-red-800';
  const icon = isAprovado ? '✅' : '❌';

  const tipoTexto = despesa.tipo === TipoDespesa.Transporte ? 'Transporte' : 'Alimentação';
  const valorFormatado = new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' }).format(despesa.valor);

  return (
    <div className={`border-l-4 p-4 rounded shadow-md ${bgColor} ${textColor}`}>
      <div className="flex items-center gap-2 mb-2">
        <span className="text-2xl">{icon}</span>
        <span className="font-bold text-lg">{despesa.status}</span>
      </div>
      <div className="space-y-1">
        <p><strong>Funcionário:</strong> {despesa.nomeFuncionario}</p>
        <p><strong>Tipo:</strong> {tipoTexto}</p>
        <p><strong>Valor:</strong> {valorFormatado}</p>
        <p className="text-sm opacity-75">
          <strong>Data:</strong> {new Date(despesa.dataCriacao).toLocaleString('pt-BR')}
        </p>
      </div>
    </div>
  );
};