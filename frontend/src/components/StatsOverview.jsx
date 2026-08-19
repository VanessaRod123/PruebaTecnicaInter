import React from 'react';
import { Users, BookOpen, Award, ArrowUpRight } from 'lucide-react';

export default function StatsOverview({
  estudiantes = [],
  materias = [],
  profesores = [],
  vistaActiva = 'estudiantes',
  alSeleccionarVista,
}) {
  const totalEstudiantes = estudiantes.length;
  const totalInscripciones = estudiantes.reduce((acc, e) => acc + (e.totalMaterias || e.materiasInscritas?.length || 0), 0);

  const estadisticas = [
    {
      id: 'estudiantes',
      titulo: 'Estudiantes Inscritos',
      valor: totalEstudiantes,
      subtitulo: `${totalInscripciones} materias inscritas en total`,
      icono: Users,
      color: 'stat-card-blue',
      accion: 'Ver Directorio de Alumnos',
    },
    {
      id: 'materias',
      titulo: 'Materias Disponibles',
      valor: materias.length || 10,
      subtitulo: '3 créditos por materia',
      icono: BookOpen,
      color: 'stat-card-purple',
      accion: 'Ver Catálogo de Materias',
    },
    {
      id: 'profesores',
      titulo: 'Cuerpo Docente',
      valor: profesores.length || 5,
      subtitulo: '2 materias por profesor',
      icono: Award,
      color: 'stat-card-emerald',
      accion: 'Ver Lista de Profesores',
    },
  ];

  return (
    <section className="stats-section">
      <div className="stats-grid">
        {estadisticas.map((stat) => {
          const ComponenteIcono = stat.icono;
          const esActiva = vistaActiva === stat.id;

          return (
            <div
              key={stat.id}
              onClick={() => alSeleccionarVista && alSeleccionarVista(stat.id)}
              className={`stat-card ${stat.color} stat-card-clickable ${
                esActiva ? 'stat-card-active' : ''
              }`}
              title={`Clic para ver ${stat.titulo}`}
              role="button"
              tabIndex={0}
            >
              <div className="stat-card-header">
                <span className="stat-card-title">{stat.titulo}</span>
                <div className="stat-card-icon-wrapper">
                  <ComponenteIcono size={20} />
                </div>
              </div>
              <div className="stat-card-body">
                <span className="stat-card-value">{stat.valor}</span>
                <span className="stat-card-sub">{stat.subtitulo}</span>
              </div>

              <div className="stat-card-footer-action">
                <span className={`action-hint ${esActiva ? 'active-hint' : ''}`}>
                  {esActiva ? '● Viendo ahora' : stat.accion}
                </span>
                <ArrowUpRight size={14} className="action-arrow" />
              </div>
            </div>
          );
        })}
      </div>
    </section>
  );
}
