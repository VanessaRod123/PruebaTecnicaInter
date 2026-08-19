import React, { useEffect } from 'react';
import { CheckCircle2, AlertCircle, Info, X } from 'lucide-react';

export default function Toast({ message, type = 'success', onClose, duration = 4000 }) {
  useEffect(() => {
    if (!message) return;
    const timer = setTimeout(() => {
      onClose();
    }, duration);
    return () => clearTimeout(timer);
  }, [message, duration, onClose]);

  if (!message) return null;

  const icons = {
    success: <CheckCircle2 size={18} className="toast-icon-success" />,
    error: <AlertCircle size={18} className="toast-icon-error" />,
    info: <Info size={18} className="toast-icon-info" />,
  };

  return (
    <div className={`toast-notification toast-${type}`}>
      <div className="toast-icon">{icons[type] || icons.info}</div>
      <div className="toast-message">{message}</div>
      <button onClick={onClose} className="toast-close-btn" aria-label="Cerrar notificación">
        <X size={14} />
      </button>
    </div>
  );
}
