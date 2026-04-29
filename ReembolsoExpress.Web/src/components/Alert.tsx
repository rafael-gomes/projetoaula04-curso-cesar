import React from 'react';

interface AlertProps {
  message: string;
  type?: 'error' | 'success';
}

export const Alert: React.FC<AlertProps> = ({ message, type = 'error' }) => {
  const bgColor = type === 'error' ? 'bg-red-100 border-red-400 text-red-700' : 'bg-green-100 border-green-400 text-green-700';

  return (
    <div className={`border-l-4 p-4 mb-4 ${bgColor}`} role="alert">
      <p className="font-bold">{type === 'error' ? 'Erro' : 'Sucesso'}</p>
      <p>{message}</p>
    </div>
  );
};