import React, { useState, useEffect, useCallback } from 'react';
import { clienteApi } from './api/apiClient';
import Navbar from './components/Navbar';
import StatsOverview from './components/StatsOverview';
import StudentList from './components/StudentList';
import SubjectsCatalog from './components/SubjectsCatalog';
import ProfessorsCatalog from './components/ProfessorsCatalog';
import StudentFormModal from './components/StudentFormModal';
import ClassmatesModal from './components/ClassmatesModal';
import DeleteConfirmModal from './components/DeleteConfirmModal';
import Toast from './components/Toast';
import { RefreshCw, AlertTriangle, Users, BookOpen, Award } from 'lucide-react';

export default function App() {
  const [estudiantes, setEstudiantes] = useState([]);
  const [materias, setMaterias] = useState([]);
  const [profesores, setProfesores] = useState([]);

  // Control de Vista Activa ('estudiantes' | 'materias' | 'profesores')
  const [vistaActiva, setVistaActiva] = useState('estudiantes');

  const [cargandoEstudiantes, setCargandoEstudiantes] = useState(true);
  const [enviandoFormulario, setEnviandoFormulario] = useState(false);
  const [cargandoCompaneros, setCargandoCompaneros] = useState(false);

  // Modales
  const [modalFormularioAbierto, setModalFormularioAbierto] = useState(false);
  const [estudianteEnEdicion, setEstudianteEnEdicion] = useState(null);

  const [modalCompanerosAbierto, setModalCompanerosAbierto] = useState(false);
  const [estudianteSeleccionadoCompaneros, setEstudianteSeleccionadoCompaneros] = useState(null);
  const [datosCompaneros, setDatosCompaneros] = useState(null);

  const [modalEliminarAbierto, setModalEliminarAbierto] = useState(false);
  const [estudianteAEliminar, setEstudianteAEliminar] = useState(null);

  // Notificaciones Toast
  const [notificacion, setNotificacion] = useState({ mensaje: '', tipo: 'success' });
  const [errorConexion, setErrorConexion] = useState('');

  const mostrarNotificacion = (mensaje, tipo = 'success') => {
    setNotificacion({ mensaje, tipo });
  };

  const cerrarNotificacion = () => {
    setNotificacion({ mensaje: '', tipo: 'success' });
  };

  // Cargar catálogo de materias y profesores
  const cargarDatosCatalogo = useCallback(async () => {
    try {
      const [datosMaterias, datosProfesores] = await Promise.all([
        clienteApi.obtenerMaterias(),
        clienteApi.obtenerProfesores(),
      ]);
      setMaterias(datosMaterias || []);
      setProfesores(datosProfesores || []);
      setErrorConexion('');
    } catch (err) {
      console.error('Error al cargar catálogo de materias y profesores:', err);
      setErrorConexion(err.message || 'No se pudo conectar con la API de .NET Core.');
    }
  }, []);

  // Cargar lista de estudiantes
  const cargarEstudiantes = useCallback(async () => {
    setCargandoEstudiantes(true);
    try {
      const datosEstudiantes = await clienteApi.obtenerEstudiantes();
      setEstudiantes(datosEstudiantes || []);
      setErrorConexion('');
    } catch (err) {
      console.error('Error al cargar estudiantes:', err);
      setErrorConexion(err.message || 'No se pudo conectar con la API.');
    } finally {
      setCargandoEstudiantes(false);
    }
  }, []);

  useEffect(() => {
    cargarDatosCatalogo();
    cargarEstudiantes();
  }, [cargarDatosCatalogo, cargarEstudiantes]);

  // Abrir modal de creación
  const manejarAbrirModalCrear = () => {
    setEstudianteEnEdicion(null);
    setModalFormularioAbierto(true);
  };

  // Abrir modal de edición
  const manejarAbrirModalEditar = (estudiante) => {
    setEstudianteEnEdicion(estudiante);
    setModalFormularioAbierto(true);
  };

  // Guardar (Crear o Actualizar) Estudiante
  const manejarEnvioFormulario = async (datosFormulario) => {
    setEnviandoFormulario(true);
    try {
      if (estudianteEnEdicion) {
        await clienteApi.actualizarEstudiante(estudianteEnEdicion.id, datosFormulario);
        mostrarNotificacion('Estudiante actualizado exitosamente.', 'success');
      } else {
        await clienteApi.crearEstudiante(datosFormulario);
        mostrarNotificacion('Estudiante registrado exitosamente.', 'success');
      }
      setModalFormularioAbierto(false);
      setEstudianteEnEdicion(null);
      await cargarEstudiantes();
      setVistaActiva('estudiantes'); // Volver a la vista de estudiantes tras guardar
    } catch (err) {
      console.error('Error al guardar estudiante:', err);
      throw err;
    } finally {
      setEnviandoFormulario(false);
    }
  };

  // Ver compañeros de clase
  const manejarVerCompaneros = async (estudiante) => {
    setEstudianteSeleccionadoCompaneros(estudiante);
    setModalCompanerosAbierto(true);
    setCargandoCompaneros(true);
    setDatosCompaneros(null);

    try {
      const datos = await clienteApi.obtenerCompanerosEstudiante(estudiante.id);
      setDatosCompaneros(datos);
    } catch (err) {
      console.error('Error al obtener compañeros de clase:', err);
      mostrarNotificacion(err.message || 'Error al obtener compañeros de clase.', 'error');
    } finally {
      setCargandoCompaneros(false);
    }
  };

  // Confirmar y eliminar estudiante
  const manejarAbrirModalEliminar = (estudiante) => {
    setEstudianteAEliminar(estudiante);
    setModalEliminarAbierto(true);
  };

  const manejarConfirmarEliminar = async () => {
    if (!estudianteAEliminar) return;
    setEnviandoFormulario(true);
    try {
      await clienteApi.eliminarEstudiante(estudianteAEliminar.id);
      mostrarNotificacion(`Estudiante "${estudianteAEliminar.nombreCompleto}" eliminado correctamente.`, 'success');
      setModalEliminarAbierto(false);
      setEstudianteAEliminar(null);
      await cargarEstudiantes();
    } catch (err) {
      console.error('Error al eliminar estudiante:', err);
      mostrarNotificacion(err.message || 'Error al eliminar el estudiante.', 'error');
    } finally {
      setEnviandoFormulario(false);
    }
  };

  return (
    <div className="app-layout">
      {/* Notificación Toast */}
      <Toast
        message={notificacion.mensaje}
        type={notificacion.tipo}
        onClose={cerrarNotificacion}
      />

      {/* Barra de Navegación */}
      <Navbar alAbrirModalCrear={manejarAbrirModalCrear} />

      {/* Contenido Principal */}
      <main className="main-content">
        {/* Banner de error si la API no está disponible */}
        {errorConexion && (
          <div className="connection-error-banner">
            <div className="banner-content">
              <AlertTriangle size={20} className="banner-icon" />
              <div>
                <strong>Aviso de Conexión:</strong> {errorConexion}
              </div>
            </div>
            <button
              onClick={() => {
                cargarDatosCatalogo();
                cargarEstudiantes();
              }}
              className="btn btn-sm btn-outline-white"
            >
              <RefreshCw size={14} /> Reintentar
            </button>
          </div>
        )}

        {/* Tarjetas de Métricas Interactivas (Hacer clic cambia de vista) */}
        <StatsOverview
          estudiantes={estudiantes}
          materias={materias}
          profesores={profesores}
          vistaActiva={vistaActiva}
          alSeleccionarVista={setVistaActiva}
        />

        {/* Sección Principal con Navegación por Pestañas */}
        <section className="students-section">
          <div className="section-title-bar">
            <div>
              <h2 className="section-heading">
                {vistaActiva === 'estudiantes' && 'Directorio de Estudiantes e Inscripciones'}
                {vistaActiva === 'materias' && 'Catálogo de Materias Disponibles'}
                {vistaActiva === 'profesores' && 'Cuerpo Docente Universitario'}
              </h2>
              <p className="section-subheading">
                {vistaActiva === 'estudiantes' && 'Administra los registros, consulta las asignaturas inscritas y visualiza los compañeros de aula.'}
                {vistaActiva === 'materias' && 'Consulta las 10 asignaturas ofertadas (3 créditos c/u), docentes asignados y alumnos matriculados.'}
                {vistaActiva === 'profesores' && 'Conoce a los 5 profesores titulares y las 2 materias dictadas por cada uno.'}
              </p>
            </div>

            {/* Pestañas de Vista y Acción */}
            <div className="view-tabs-group">
              <button
                onClick={() => setVistaActiva('estudiantes')}
                className={`tab-btn ${vistaActiva === 'estudiantes' ? 'tab-btn-active' : ''}`}
                id="tab-estudiantes"
              >
                <Users size={16} />
                <span>Alumnos ({estudiantes.length})</span>
              </button>

              <button
                onClick={() => setVistaActiva('materias')}
                className={`tab-btn ${vistaActiva === 'materias' ? 'tab-btn-active' : ''}`}
                id="tab-materias"
              >
                <BookOpen size={16} />
                <span>Materias ({materias.length})</span>
              </button>

              <button
                onClick={() => setVistaActiva('profesores')}
                className={`tab-btn ${vistaActiva === 'profesores' ? 'tab-btn-active' : ''}`}
                id="tab-profesores"
              >
                <Award size={16} />
                <span>Profesores ({profesores.length})</span>
              </button>

              <button
                onClick={() => {
                  cargarDatosCatalogo();
                  cargarEstudiantes();
                }}
                className="btn btn-secondary btn-icon-only ml-2"
                title="Refrescar datos"
                aria-label="Refrescar datos"
              >
                <RefreshCw size={16} className={cargandoEstudiantes ? 'spin' : ''} />
              </button>
            </div>
          </div>

          {/* Vistas Dinámicas */}
          {vistaActiva === 'estudiantes' && (
            <StudentList
              estudiantes={estudiantes}
              alEditarEstudiante={manejarAbrirModalEditar}
              alEliminarEstudiante={manejarAbrirModalEliminar}
              alVerCompaneros={manejarVerCompaneros}
              alAbrirModalCrear={manejarAbrirModalCrear}
              cargando={cargandoEstudiantes}
            />
          )}

          {vistaActiva === 'materias' && (
            <SubjectsCatalog
              materias={materias}
              estudiantes={estudiantes}
              alAbrirModalCrear={manejarAbrirModalCrear}
            />
          )}

          {vistaActiva === 'profesores' && (
            <ProfessorsCatalog
              profesores={profesores}
              materias={materias}
            />
          )}
        </section>
      </main>

      {/* Modal Crear / Editar Estudiante */}
      <StudentFormModal
        estaAbierto={modalFormularioAbierto}
        alCerrar={() => setModalFormularioAbierto(false)}
        alEnviar={manejarEnvioFormulario}
        datosIniciales={estudianteEnEdicion}
        materias={materias}
        cargando={enviandoFormulario}
      />

      {/* Modal Ver Compañeros de Clase */}
      <ClassmatesModal
        estaAbierto={modalCompanerosAbierto}
        alCerrar={() => setModalCompanerosAbierto(false)}
        estudiante={estudianteSeleccionadoCompaneros}
        datosCompaneros={datosCompaneros}
        cargando={cargandoCompaneros}
      />

      {/* Modal Confirmar Eliminación */}
      <DeleteConfirmModal
        estaAbierto={modalEliminarAbierto}
        alCerrar={() => setModalEliminarAbierto(false)}
        alConfirmar={manejarConfirmarEliminar}
        estudiante={estudianteAEliminar}
        cargando={enviandoFormulario}
      />

      {/* Footer */}
      <footer className="app-footer">
        <p>Prueba Técnica Inter &bull; Arquitectura Hexagonal con .NET Core 8 Web API, EF Core Code-First (SQL Server) y React Vite.</p>
      </footer>
    </div>
  );
}
