import { useState } from 'react';
import { DespesaForm } from './components/DespesaForm';
import { ResultadoCard } from './components/ResultadoCard';
import { Alert } from './components/Alert';
import { cadastrarDespesa, getErrorMessage } from './services/api';
import type { DespesaRequest, DespesaResponse } from './types';

function App() {
  const [resultado, setResultado] = useState<DespesaResponse | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [isLoading, setIsLoading] = useState(false);

  const handleSubmit = async (data: DespesaRequest) => {
    setIsLoading(true);
    setError(null);
    setResultado(null);

    try {
      const despesa = await cadastrarDespesa(data);
      setResultado(despesa);
    } catch (err) {
      setError(getErrorMessage(err));
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <div className="min-h-screen py-8 px-4">
      <div className="max-w-md mx-auto">
        <div className="text-center mb-8">
          <h1 className="text-3xl font-bold text-gray-800 mb-2">Reembolso Express</h1>
          <p className="text-gray-600">Registre suas despesas corporativas</p>
        </div>

        <div className="bg-white rounded-lg shadow-md p-6 mb-6">
          <DespesaForm onSubmit={handleSubmit} isLoading={isLoading} />
        </div>

        {error && (
          <Alert message={error} type="error" />
        )}

        {resultado && (
          <ResultadoCard despesa={resultado} />
        )}

        <div className="mt-8 text-center text-sm text-gray-500">
          <p>Limite para alimentação: R$ 100,00</p>
          <p>Transporte sem limite</p>
        </div>
      </div>
    </div>
  );
}

export default App;