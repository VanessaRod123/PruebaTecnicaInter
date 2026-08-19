import React from 'react';
import { AlertTriangle, Trash2, X } from 'lucide-react';

export default function DeleteConfirmModal({
  estaAbierto,
  alCerrar,
  alConfirmar,
  estudiante,
  cargando = false,
}) {
  if (!estaAbierto || !estudiante) return null;

  return (
    <div className="modal-backdrop" onClick={alCerrar}>
      <div className="modal-content modal-sm" onClick={(e) => e.stopPropagation()}>
        <div className="modal-header">
          <div className="modal-title-group">
            <div className="modal-icon-badge modal-icon-danger">
              <AlertTriangle size={20} />
            </div>
            <div>
              <h2 className="modal-title text-danger">Eliminar Estudiante</h2>
              <p className="modal-subtitle">Esta acción no se puede deshacer.</p>
            </div>
          </div>
          <button onClick={alCerrar} className="btn-icon btn-close" aria-label="Cerrar">
            <X size={20} />
          </button>
        </div>

        <div className="modal-body py-4">
          <p className="confirm-text">
            ¿Estás seguro de que deseas eliminar permanentemente al estudiante{' '}
            <strong>{estudiante.nombreCompleto}</strong> (Doc: {estudiante.numeroDocumento})?
          </p>
          <p className="confirm-subtext">
            Se eliminarán también todas sus inscripciones asociadas a materias.
          </p>
        </div>

        <div className="modal-footer">
          <button
            type="button"
            onClick={alCerrar}
            className="btn btn-secondary"
            disabled={cargando}
          >
            Cancelar
          </button>
          <button
            type="button"
            onClick={alConfirmar}
            className="btn btn-danger btn-with-icon"
            disabled={cargando}
            id="btn-confirmar-eliminar"
          >
            <Trash2 size={16} />
            <span>{cargando ? 'Eliminando...' : 'Sí, Eliminar'}</span>
          </button>
        </div>
      </div>
    </div>
  );
}
