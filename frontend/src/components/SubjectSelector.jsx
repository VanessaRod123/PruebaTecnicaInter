import React, { useMemo } from 'react';
import { UserCheck, AlertTriangle, CheckCircle, Info, Lock } from 'lucide-react';

export default function SubjectSelector({
  materias = [],
  materiaIdsSeleccionados = [],
  alCambiar,
  deshabilitado = false,
}) {
  const maximoMaterias = 3;
  const maximoCreditos = 9;

  // Mapa de profesores con materias ya seleccionadas
  const mapaProfesoresSeleccionados = useMemo(() => {
    const mapa = new Map(); // profesorId -> materiaId
    for (const materiaId of materiaIdsSeleccionados) {
      const mat = materias.find((m) => m.id === materiaId);
      if (mat) {
        mapa.set(mat.profesorId, mat.id);
      }
    }
    return mapa;
  }, [materiaIdsSeleccionados, materias]);

  const creditosActuales = materiaIdsSeleccionados.length * 3;
  const esLimiteAlcanzado = materiaIdsSeleccionados.length >= maximoMaterias;

  const alternarMateria = (materia) => {
    if (deshabilitado) return;

    const estaSeleccionada = materiaIdsSeleccionados.includes(materia.id);

    if (estaSeleccionada) {
      // Deseleccionar materia
      alCambiar(materiaIdsSeleccionados.filter((id) => id !== materia.id));
    } else {
      // Verificar si ya alcanzó el máximo de 3 materias
      if (esLimiteAlcanzado) {
        return;
      }

      // Verificar si ya hay otra materia del mismo profesor seleccionada
      if (mapaProfesoresSeleccionados.has(materia.profesorId)) {
        return;
      }

      // Agregar materia
      alCambiar([...materiaIdsSeleccionados, materia.id]);
    }
  };

  return (
    <div className="subject-selector-container">
      {/* Barra de progreso y contadores de reglas de negocio */}
      <div className="selection-stats-bar">
        <div className="stats-info">
          <div className="stat-pill">
            <span className="stat-label">Materias:</span>
            <span className={`stat-value ${materiaIdsSeleccionados.length === maximoMaterias ? 'stat-full' : ''}`}>
              {materiaIdsSeleccionados.length} / {maximoMaterias}
            </span>
          </div>
          <div className="stat-pill">
            <span className="stat-label">Créditos:</span>
            <span className={`stat-value ${creditosActuales === maximoCreditos ? 'stat-full' : ''}`}>
              {creditosActuales} / {maximoCreditos} pts
            </span>
          </div>
        </div>

        <div className="rules-indicator">
          {materiaIdsSeleccionados.length === 0 && (
            <span className="rule-hint">
              <Info size={14} /> Selecciona hasta 3 materias (1 por cada profesor).
            </span>
          )}
          {materiaIdsSeleccionados.length > 0 && materiaIdsSeleccionados.length < maximoMaterias && (
            <span className="rule-hint rule-progress">
              <CheckCircle size={14} /> Puedes seleccionar {maximoMaterias - materiaIdsSeleccionados.length} materia(s) más.
            </span>
          )}
          {esLimiteAlcanzado && (
            <span className="rule-hint rule-complete">
              <CheckCircle size={14} /> ¡Límite máximo alcanzado (9 créditos)!
            </span>
          )}
        </div>
      </div>

      {/* Grilla de Materias */}
      <div className="subjects-grid">
        {materias.map((materia) => {
          const estaSeleccionada = materiaIdsSeleccionados.includes(materia.id);
          const tieneMismoProfesorSeleccionado =
            !estaSeleccionada &&
            mapaProfesoresSeleccionados.has(materia.profesorId) &&
            mapaProfesoresSeleccionados.get(materia.profesorId) !== materia.id;

          const bloqueadoPorLimite = !estaSeleccionada && esLimiteAlcanzado;
          const tarjetaDeshabilitada = deshabilitado || tieneMismoProfesorSeleccionado || bloqueadoPorLimite;

          return (
            <div
              key={materia.id}
              onClick={() => !tarjetaDeshabilitada && alternarMateria(materia)}
              className={`subject-card ${estaSeleccionada ? 'selected' : ''} ${
                tarjetaDeshabilitada ? 'disabled' : ''
              }`}
              role="checkbox"
              aria-checked={estaSeleccionada}
              tabIndex={tarjetaDeshabilitada ? -1 : 0}
            >
              {/* Encabezado de la Tarjeta */}
              <div className="card-top">
                <span className="subject-code">{materia.codigo}</span>
                <span className="credits-badge">{materia.creditos} Créditos</span>
              </div>

              {/* Título de la Materia */}
              <h4 className="subject-title">{materia.nombre}</h4>

              {/* Información del Profesor */}
              <div className="professor-info">
                <UserCheck size={15} className="prof-icon" />
                <span className="prof-name">{materia.nombreProfesor}</span>
              </div>

              {/* Estado / Badge de Validación Visual */}
              <div className="card-status-footer">
                {estaSeleccionada && (
                  <span className="status-badge badge-selected">
                    <CheckCircle size={13} /> Seleccionada
                  </span>
                )}
                {tieneMismoProfesorSeleccionado && (
                  <span className="status-badge badge-blocked-prof" title="Ya seleccionaste una materia con este profesor">
                    <AlertTriangle size={13} /> Mismo profesor ya elegido
                  </span>
                )}
                {bloqueadoPorLimite && !tieneMismoProfesorSeleccionado && (
                  <span className="status-badge badge-blocked-limit">
                    <Lock size={13} /> Límite de 3 materias
                  </span>
                )}
                {!estaSeleccionada && !tarjetaDeshabilitada && (
                  <span className="status-badge badge-available">
                    + Clic para inscribir
                  </span>
                )}
              </div>
            </div>
          );
        })}
      </div>
    </div>
  );
}
