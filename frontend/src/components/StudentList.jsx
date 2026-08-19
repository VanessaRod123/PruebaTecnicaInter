import React, { useState, useMemo } from 'react';
import { Search, Users, Edit, Trash2, Plus } from 'lucide-react';

export default function StudentList({
  estudiantes = [],
  alEditarEstudiante,
  alEliminarEstudiante,
  alVerCompaneros,
  alAbrirModalCrear,
  cargando = false,
}) {
  const [terminoBusqueda, setTerminoBusqueda] = useState('');

  const estudiantesFiltrados = useMemo(() => {
    if (!terminoBusqueda.trim()) return estudiantes;
    const termino = terminoBusqueda.toLowerCase().trim();
    return estudiantes.filter((e) => {
      const coincideNombre = e.nombreCompleto?.toLowerCase().includes(termino);
      const coincideDoc = e.numeroDocumento?.toLowerCase().includes(termino);
      const coincideCorreo = e.correo?.toLowerCase().includes(termino);
      const coincideMateria = e.materiasInscritas?.some((m) =>
        m.nombre.toLowerCase().includes(termino) || m.nombreProfesor.toLowerCase().includes(termino)
      );
      return coincideNombre || coincideDoc || coincideCorreo || coincideMateria;
    });
  }, [estudiantes, terminoBusqueda]);

  return (
    <div className="student-list-container">
      <div className="list-toolbar">
        <div className="search-box">
          <Search size={18} className="search-icon" />
          <input
            type="text"
            placeholder="Buscar por nombre, documento, correo o materia..."
            value={terminoBusqueda}
            onChange={(e) => setTerminoBusqueda(e.target.value)}
            className="search-input"
          />
          {terminoBusqueda && (
            <button onClick={() => setTerminoBusqueda('')} className="search-clear-btn">
              &times;
            </button>
          )}
        </div>

        <div className="list-count-badge">
          Mostrando <strong>{estudiantesFiltrados.length}</strong> de <strong>{estudiantes.length}</strong> estudiantes
        </div>
      </div>

      {cargando ? (
        <div className="loading-state">
          <div className="spinner"></div>
          <p>Cargando información académica...</p>
        </div>
      ) : estudiantesFiltrados.length === 0 ? (
        <div className="empty-state">
          <div className="empty-icon-box">
            <Users size={48} />
          </div>
          <h3>{terminoBusqueda ? 'No se encontraron resultados' : 'No hay estudiantes registrados'}</h3>
          <p>
            {terminoBusqueda
              ? 'Intenta con otro término de búsqueda o limpia el filtro.'
              : 'Comienza registrando al primer estudiante e inscribiendo sus materias.'}
          </p>
          {!terminoBusqueda && (
            <button onClick={alAbrirModalCrear} className="btn btn-primary btn-with-icon mt-4">
              <Plus size={18} />
              <span>Registrar Estudiante</span>
            </button>
          )}
        </div>
      ) : (
        <div className="table-responsive">
          <table className="data-table">
            <thead>
              <tr>
                <th>Estudiante</th>
                <th>Documento</th>
                <th>Contacto</th>
                <th>Materias Inscritas</th>
                <th className="text-center">Créditos</th>
                <th className="text-right">Acciones</th>
              </tr>
            </thead>
            <tbody>
              {estudiantesFiltrados.map((estudiante) => {
                const totalCreditos = estudiante.totalCreditos || 0;
                const totalMaterias = estudiante.totalMaterias || estudiante.materiasInscritas?.length || 0;

                return (
                  <tr key={estudiante.id} className="student-row">
                    <td>
                      <div className="student-identity">
                        <div className="avatar-circle">
                          {estudiante.nombre?.[0]}
                          {estudiante.apellido?.[0]}
                        </div>
                        <div>
                          <div className="student-name">{estudiante.nombreCompleto}</div>
                          <span className="student-id-tag">ID: #{estudiante.id}</span>
                        </div>
                      </div>
                    </td>

                    <td>
                      <span className="doc-badge">{estudiante.numeroDocumento}</span>
                    </td>

                    <td>
                      <div className="email-text">{estudiante.correo}</div>
                    </td>

                    <td>
                      <div className="enrolled-subjects-cell">
                        {estudiante.materiasInscritas && estudiante.materiasInscritas.length > 0 ? (
                          <div className="subject-tags-list">
                            {estudiante.materiasInscritas.map((m) => (
                              <div key={m.id} className="subject-tag-badge" title={`Prof. ${m.nombreProfesor}`}>
                                <span className="sub-code">{m.codigo}:</span>
                                <span className="sub-name">{m.nombre}</span>
                                <span className="sub-prof">({m.nombreProfesor})</span>
                              </div>
                            ))}
                          </div>
                        ) : (
                          <span className="no-subjects-badge">Sin materias inscritas</span>
                        )}
                      </div>
                    </td>

                    <td className="text-center">
                      <div className="credit-pill-wrapper">
                        <span className={`credit-pill ${totalCreditos === 9 ? 'pill-complete' : 'pill-partial'}`}>
                          {totalCreditos} / 9 pts
                        </span>
                        <span className="subjects-count-sub">{totalMaterias} / 3 materias</span>
                      </div>
                    </td>

                    <td className="text-right">
                      <div className="action-buttons-group">
                        <button
                          onClick={() => alVerCompaneros(estudiante)}
                          className="btn-action btn-classmates"
                          title="Ver compañeros de clase con quienes comparte cada materia"
                          id={`btn-companeros-${estudiante.id}`}
                        >
                          <Users size={16} />
                          <span className="btn-label">Compañeros</span>
                        </button>

                        <button
                          onClick={() => alEditarEstudiante(estudiante)}
                          className="btn-action btn-edit"
                          title="Editar estudiante e inscripciones"
                          id={`btn-editar-${estudiante.id}`}
                        >
                          <Edit size={16} />
                        </button>

                        <button
                          onClick={() => alEliminarEstudiante(estudiante)}
                          className="btn-action btn-delete"
                          title="Eliminar estudiante"
                          id={`btn-eliminar-${estudiante.id}`}
                        >
                          <Trash2 size={16} />
                        </button>
                      </div>
                    </td>
                  </tr>
                );
              })}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
}
