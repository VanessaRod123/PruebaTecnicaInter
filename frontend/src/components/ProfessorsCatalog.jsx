import React, { useState, useMemo } from 'react';
import { Award, Search, Mail, BookOpen, UserCheck, Layers } from 'lucide-react';

export default function ProfessorsCatalog({ profesores = [], materias = [] }) {
  const [terminoBusqueda, setTerminoBusqueda] = useState('');

  // Vincular materias a cada profesor si no vienen anidadas
  const profesoresConMaterias = useMemo(() => {
    return profesores.map((prof) => {
      const materiasDelProfesor = materias.filter((m) => m.profesorId === prof.id);
      return {
        ...prof,
        materiasAsignadas: materiasDelProfesor.length > 0 ? materiasDelProfesor : (prof.materias || []),
      };
    });
  }, [profesores, materias]);

  const profesoresFiltrados = useMemo(() => {
    if (!terminoBusqueda.trim()) return profesoresConMaterias;
    const termino = terminoBusqueda.toLowerCase().trim();
    return profesoresConMaterias.filter(
      (p) =>
        p.nombreCompleto?.toLowerCase().includes(termino) ||
        p.correo?.toLowerCase().includes(termino) ||
        p.materiasAsignadas?.some((m) => m.nombre.toLowerCase().includes(termino))
    );
  }, [profesoresConMaterias, terminoBusqueda]);

  return (
    <div className="professors-catalog-container">
      <div className="list-toolbar">
        <div className="search-box">
          <Search size={18} className="search-icon" />
          <input
            type="text"
            placeholder="Buscar docente por nombre, correo o materia asignada..."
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
          Mostrando <strong>{profesoresFiltrados.length}</strong> de <strong>{profesores.length}</strong> docentes registrados
        </div>
      </div>

      <div className="professors-grid">
        {profesoresFiltrados.map((profesor) => (
          <div key={profesor.id} className="professor-card">
            <div className="professor-card-header">
              <div className="professor-avatar">
                {profesor.nombre?.[0]}
                {profesor.apellido?.[0]}
              </div>
              <div>
                <h3 className="professor-name">{profesor.nombreCompleto}</h3>
                <div className="professor-email">
                  <Mail size={13} />
                  <span>{profesor.correo}</span>
                </div>
              </div>
            </div>

            <div className="professor-subjects-box">
              <div className="subjects-box-header">
                <BookOpen size={14} />
                <span>Materias a Cargo (Máx. 2 materias):</span>
              </div>

              <div className="professor-subjects-list">
                {profesor.materiasAsignadas && profesor.materiasAsignadas.length > 0 ? (
                  profesor.materiasAsignadas.map((materia) => (
                    <div key={materia.id} className="prof-subject-item">
                      <span className="prof-sub-code">{materia.codigo}</span>
                      <span className="prof-sub-name">{materia.nombre}</span>
                      <span className="prof-sub-credits">3 Créditos</span>
                    </div>
                  ))
                ) : (
                  <p className="no-subjects-text">Sin materias asignadas.</p>
                )}
              </div>
            </div>
          </div>
        ))}
      </div>
    </div>
  );
}
