import React from 'react';
import { X, Users, BookOpen, GraduationCap, UserCheck, AlertCircle } from 'lucide-react';

export default function ClassmatesModal({
  estaAbierto,
  alCerrar,
  estudiante,
  datosCompaneros,
  cargando = false,
}) {
  if (!estaAbierto) return null;

  return (
    <div className="modal-backdrop" onClick={alCerrar}>
      <div className="modal-content modal-md" onClick={(e) => e.stopPropagation()}>
        {/* Encabezado */}
        <div className="modal-header">
          <div className="modal-title-group">
            <div className="modal-icon-badge modal-icon-purple">
              <Users size={20} />
            </div>
            <div>
              <h2 className="modal-title">Compañeros de Clase</h2>
              <p className="modal-subtitle">
                Estudiante: <strong>{estudiante?.nombreCompleto || datosCompaneros?.nombreEstudiante}</strong>
              </p>
            </div>
          </div>
          <button onClick={alCerrar} className="btn-icon btn-close" aria-label="Cerrar modal">
            <X size={20} />
          </button>
        </div>

        {/* Cuerpo del Modal */}
        <div className="modal-body">
          {cargando ? (
            <div className="loading-state py-8">
              <div className="spinner"></div>
              <p>Consultando compañeros de clase...</p>
            </div>
          ) : !datosCompaneros || !datosCompaneros.clasesInscritas || datosCompaneros.clasesInscritas.length === 0 ? (
            <div className="empty-state py-8">
              <BookOpen size={40} className="text-gray-400 mb-2" />
              <h4>Sin materias inscritas</h4>
              <p>El estudiante aún no tiene materias inscritas para mostrar compañeros.</p>
            </div>
          ) : (
            <div className="classmates-classes-list">
              <p className="classmates-intro-text">
                A continuación se listan las materias inscritas por el estudiante y <strong>únicamente los nombres</strong> de los compañeros con quienes comparte cada aula:
              </p>

              {datosCompaneros.clasesInscritas.map((clase) => (
                <div key={clase.materiaId} className="classmate-subject-card">
                  {/* Encabezado de la materia */}
                  <div className="classmate-card-header">
                    <div className="subject-info-title">
                      <span className="code-pill">{clase.codigoMateria}</span>
                      <h4 className="title-text">{clase.nombreMateria}</h4>
                    </div>
                    <span className="classmates-count-badge">
                      {clase.companeros.length === 1
                        ? '1 compañero'
                        : `${clase.companeros.length} compañeros`}
                    </span>
                  </div>

                  <div className="classmate-prof-row">
                    <UserCheck size={14} />
                    <span>Docente: <strong>{clase.nombreProfesor}</strong></span>
                  </div>

                  {/* Listado de Nombres de Compañeros */}
                  <div className="classmates-names-box">
                    <div className="names-box-header">
                      <GraduationCap size={15} />
                      <span>Alumnos en esta clase:</span>
                    </div>

                    {clase.companeros && clase.companeros.length > 0 ? (
                      <ul className="classmates-names-grid">
                        {clase.companeros.map((nombre, index) => (
                          <li key={index} className="classmate-name-item">
                            <div className="classmate-bullet"></div>
                            <span className="classmate-name">{nombre}</span>
                          </li>
                        ))}
                      </ul>
                    ) : (
                      <div className="no-classmates-msg">
                        <AlertCircle size={14} />
                        <span>Actualmente ningún otro estudiante está inscrito en esta materia.</span>
                      </div>
                    )}
                  </div>
                </div>
              ))}
            </div>
          )}
        </div>

        {/* Footer */}
        <div className="modal-footer">
          <button onClick={alCerrar} className="btn btn-secondary w-full">
            Cerrar
          </button>
        </div>
      </div>
    </div>
  );
}
