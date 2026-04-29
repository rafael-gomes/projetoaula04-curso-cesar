import React, { useState } from 'react';
import { TipoDespesa, type DespesaRequest, type TipoDespesaType } from '../types';

interface DespesaFormProps {
  onSubmit: (data: DespesaRequest) => Promise<void>;
  isLoading: boolean;
}

export const DespesaForm: React.FC<DespesaFormProps> = ({ onSubmit, isLoading }) => {
  const [nomeFuncionario, setNomeFuncionario] = useState('');
  const [tipo, setTipo] = useState<TipoDespesaType>(TipoDespesa.Transporte);
  const [valor, setValor] = useState('');
  const [errors, setErrors] = useState<{ nome?: string; valor?: string }>({});

  const validate = (): boolean => {
    const newErrors: { nome?: string; valor?: string } = {};

    if (!nomeFuncionario.trim()) {
      newErrors.nome = 'Nome do funcionário é obrigatório';
    } else if (nomeFuncionario.trim().length < 2) {
      newErrors.nome = 'Nome deve ter pelo menos 2 caracteres';
    }

    if (!valor) {
      newErrors.valor = 'Valor é obrigatório';
    } else if (parseFloat(valor) <= 0) {
      newErrors.valor = 'Valor deve ser maior que zero';
    }

    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!validate()) return;

    await onSubmit({
      nomeFuncionario: nomeFuncionario.trim(),
      tipo,
      valor: parseFloat(valor),
    });
  };

  return (
    <form onSubmit={handleSubmit} className="space-y-4">
      <div>
        <label htmlFor="nomeFuncionario" className="block text-sm font-medium text-gray-700 mb-1">
          Nome do Funcionário
        </label>
        <input
          type="text"
          id="nomeFuncionario"
          value={nomeFuncionario}
          onChange={(e) => setNomeFuncionario(e.target.value)}
          className={`w-full px-3 py-2 border rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500 ${
            errors.nome ? 'border-red-500' : 'border-gray-300'
          }`}
          placeholder="Digite o nome do funcionário"
          disabled={isLoading}
        />
        {errors.nome && <p className="text-red-500 text-sm mt-1">{errors.nome}</p>}
      </div>

      <div>
        <label htmlFor="tipo" className="block text-sm font-medium text-gray-700 mb-1">
          Tipo de Despesa
        </label>
        <select
          id="tipo"
          value={tipo}
          onChange={(e) => setTipo(parseInt(e.target.value) as TipoDespesaType)}
          className="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
          disabled={isLoading}
        >
          <option value={TipoDespesa.Transporte}>Transporte</option>
          <option value={TipoDespesa.Alimentacao}>Alimentação</option>
        </select>
      </div>

      <div>
        <label htmlFor="valor" className="block text-sm font-medium text-gray-700 mb-1">
          Valor (R$)
        </label>
        <input
          type="number"
          id="valor"
          value={valor}
          onChange={(e) => setValor(e.target.value)}
          step="0.01"
          min="0.01"
          className={`w-full px-3 py-2 border rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500 ${
            errors.valor ? 'border-red-500' : 'border-gray-300'
          }`}
          placeholder="0,00"
          disabled={isLoading}
        />
        {errors.valor && <p className="text-red-500 text-sm mt-1">{errors.valor}</p>}
      </div>

      <button
        type="submit"
        disabled={isLoading}
        className="w-full bg-blue-600 text-white py-2 px-4 rounded-md hover:bg-blue-700 focus:outline-none focus:ring-2 focus:ring-blue-500 disabled:bg-gray-400 disabled:cursor-not-allowed transition-colors"
      >
        {isLoading ? 'Enviando...' : 'Registrar Despesa'}
      </button>
    </form>
  );
};