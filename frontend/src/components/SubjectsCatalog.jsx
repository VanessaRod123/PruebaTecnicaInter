import React, { useState, useMemo } from 'react';
import { BookOpen, Search, UserCheck, Users, GraduationCap, Sparkles } from 'lucide-react';

export default function SubjectsCatalog({ materias = [], estudiantes = [], alAbrirModalCrear }) {
  const [terminoBusqueda, setTerminoBusqueda] = useState('');

  // Mapear cuántos y cuáles estudiantes están inscritos en cada materia
  const materiasConInscritos = useMemo(() => {
    return materias.map((materia) => {
      const estudiantesInscritos = estudiantes.filter((est) =>
        est.materiasInscritas?.some((m) => m.id === materia.id)
      );
      return {
        ...materia,
        estudiantesInscritos,
        totalInscritos: estudiantesInscritos.length,
      };
    });
  }, [materias, estudiantes]);

  const materiasFiltradas = useMemo(() => {
    if (!terminoBusqueda.trim()) return materiasConInscritos;
    const termino = terminoBusqueda.toLowerCase().trim();
    return materiasConInscritos.filter(
      (m) =>
        m.nombre?.toLowerCase().includes(termino) ||
        m.codigo?.toLowerCase().includes(termino) ||
        m.nombreProfesor?.toLowerCase().includes(termino)
    );
  }, [materiasConInscritos, terminoBusqueda]);

  return (
    <div className="subjects-catalog-container">
      <div className="list-toolbar">
        <div className="search-box">
          <Search size={18} className="search-icon" />
          <input
            type="text"
            placeholder="Buscar materia por nombre, código o profesor..."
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
          Mostrando <strong>{materiasFiltradas.length}</strong> de <strong>{materias.length}</strong> materias disponibles
        </div>
      </div>

      <div className="catalog-grid">
        {materiasFiltradas.map((materia) => (
          <div key={materia.id} className="catalog-card">
            <div className="catalog-card-header">
              <div className="catalog-code-badge">{materia.codigo}</div>
              <span className="credits-pill">{materia.creditos} Créditos</span>
            </div>

            <h3 className="catalog-title">{materia.nombre}</h3>

            <div className="catalog-prof-box">
              <UserCheck size={16} className="prof-icon" />
              <div>
                <div className="prof-label">Docente a cargo:</div>
                <div className="prof-name-text">{materia.nombreProfesor}</div>
                {materia.correoProfesor && (
                  <div className="prof-email-text">{materia.correoProfesor}</div>
                )}
              </div>
            </div>

            <div className="catalog-enrolled-section">
              <div className="enrolled-header">
                <div className="enrolled-title">
                  <Users size={14} />
                  <span>Estudiantes Matriculados:</span>
                </div>
                <span className="enrolled-badge">
                  {materia.totalInscritos} {materia.totalInscritos === 1 ? 'alumno' : 'alumnos'}
                </span>
              </div>

              {materia.estudiantesInscritos && materia.estudiantesInscritos.length > 0 ? (
                <div className="enrolled-chips-list">
                  {materia.estudiantesInscritos.map((est) => (
                    <span key={est.id} className="enrolled-student-chip" title={est.correo}>
                      <GraduationCap size={12} />
                      {est.nombreCompleto}
                    </span>
                  ))}
                </div>
              ) : (
                <p className="no-enrolled-text">Aún no hay estudiantes inscritos en esta materia.</p>
              )}
            </div>
          </div>
        ))}
      </div>
    </div>
  );
}
