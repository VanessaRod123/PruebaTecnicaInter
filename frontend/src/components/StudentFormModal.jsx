import React, { useState, useEffect } from 'react';
import { X, UserPlus, Save, AlertCircle, CheckCircle2 } from 'lucide-react';
import SubjectSelector from './SubjectSelector';

export default function StudentFormModal({
  estaAbierto,
  alCerrar,
  alEnviar,
  datosIniciales = null,
  materias = [],
  cargando = false,
}) {
  const estaEditando = Boolean(datosIniciales);

  const [formulario, setFormulario] = useState({
    nombre: '',
    apellido: '',
    numeroDocumento: '',
    correo: '',
    materiaIds: [],
  });

  const [errorValidacion, setErrorValidacion] = useState('');

  useEffect(() => {
    if (datosIniciales) {
      setFormulario({
        nombre: datosIniciales.nombre || '',
        apellido: datosIniciales.apellido || '',
        numeroDocumento: datosIniciales.numeroDocumento || '',
        correo: datosIniciales.correo || '',
        materiaIds: datosIniciales.materiasInscritas ? datosIniciales.materiasInscritas.map((m) => m.id) : [],
      });
    } else {
      setFormulario({
        nombre: '',
        apellido: '',
        numeroDocumento: '',
        correo: '',
        materiaIds: [],
      });
    }
    setErrorValidacion('');
  }, [datosIniciales, estaAbierto]);

  if (!estaAbierto) return null;

  const manejarCambio = (e) => {
    const { name, value } = e.target;
    setFormulario((prev) => ({ ...prev, [name]: value }));
    setErrorValidacion('');
  };

  const manejarCambioMaterias = (nuevosIds) => {
    setFormulario((prev) => ({ ...prev, materiaIds: nuevosIds }));
    setErrorValidacion('');
  };

  const manejarEnvio = async (e) => {
    e.preventDefault();

    if (!formulario.nombre.trim()) {
      setErrorValidacion('El nombre del estudiante es obligatorio.');
      return;
    }
    if (!formulario.apellido.trim()) {
      setErrorValidacion('El apellido del estudiante es obligatorio.');
      return;
    }
    if (!formulario.numeroDocumento.trim()) {
      setErrorValidacion('El número de documento es obligatorio.');
      return;
    }
    if (!formulario.correo.trim() || !formulario.correo.includes('@') || !formulario.correo.includes('.')) {
      setErrorValidacion('Ingresa un correo electrónico válido.');
      return;
    }
    if (formulario.materiaIds.length > 3) {
      setErrorValidacion('Un estudiante no puede seleccionar más de 3 materias (máximo 9 créditos).');
      return;
    }

    try {
      await alEnviar({
        nombre: formulario.nombre.trim(),
        apellido: formulario.apellido.trim(),
        numeroDocumento: formulario.numeroDocumento.trim(),
        correo: formulario.correo.trim().toLowerCase(),
        materiaIds: formulario.materiaIds,
      });
    } catch (err) {
      setErrorValidacion(err.message || 'Error al procesar la solicitud.');
    }
  };

  return (
    <div className="modal-backdrop" onClick={alCerrar}>
      <div className="modal-content modal-lg" onClick={(e) => e.stopPropagation()}>
        {/* Encabezado del Modal */}
        <div className="modal-header">
          <div className="modal-title-group">
            <div className="modal-icon-badge">
              {estaEditando ? <Save size={20} /> : <UserPlus size={20} />}
            </div>
            <div>
              <h2 className="modal-title">
                {estaEditando ? 'Editar Estudiante' : 'Registrar Nuevo Estudiante'}
              </h2>
              <p className="modal-subtitle">
                Completa los datos personales y selecciona las materias a inscribir.
              </p>
            </div>
          </div>
          <button onClick={alCerrar} className="btn-icon btn-close" aria-label="Cerrar modal">
            <X size={20} />
          </button>
        </div>

        {/* Formulario */}
        <form onSubmit={manejarEnvio} className="modal-form">
          {errorValidacion && (
            <div className="alert alert-error">
              <AlertCircle size={18} />
              <span>{errorValidacion}</span>
            </div>
          )}

          <div className="form-section">
            <h3 className="section-title">1. Información Personal</h3>
            <div className="form-grid">
              <div className="form-group">
                <label htmlFor="nombre">Nombres *</label>
                <input
                  type="text"
                  id="nombre"
                  name="nombre"
                  value={formulario.nombre}
                  onChange={manejarCambio}
                  placeholder="Ej. Juan Carlos"
                  required
                  disabled={cargando}
                  className="form-control"
                />
              </div>

              <div className="form-group">
                <label htmlFor="apellido">Apellidos *</label>
                <input
                  type="text"
                  id="apellido"
                  name="apellido"
                  value={formulario.apellido}
                  onChange={manejarCambio}
                  placeholder="Ej. Pérez Gómez"
                  required
                  disabled={cargando}
                  className="form-control"
                />
              </div>

              <div className="form-group">
                <label htmlFor="numeroDocumento">Documento de Identidad *</label>
                <input
                  type="text"
                  id="numeroDocumento"
                  name="numeroDocumento"
                  value={formulario.numeroDocumento}
                  onChange={manejarCambio}
                  placeholder="Ej. 1020304050"
                  required
                  disabled={cargando}
                  className="form-control"
                />
              </div>

              <div className="form-group">
                <label htmlFor="correo">Correo Electrónico *</label>
                <input
                  type="email"
                  id="correo"
                  name="correo"
                  value={formulario.correo}
                  onChange={manejarCambio}
                  placeholder="Ej. estudiante@universidad.edu"
                  required
                  disabled={cargando}
                  className="form-control"
                />
              </div>
            </div>
          </div>

          <div className="form-section">
            <div className="section-header-row">
              <div>
                <h3 className="section-title">2. Selección de Materias</h3>
                <p className="section-desc">
                  Regla de negocio: Máximo 3 materias (9 créditos) y deben ser dictadas por profesores distintos.
                </p>
              </div>
            </div>

            <SubjectSelector
              materias={materias}
              materiaIdsSeleccionados={formulario.materiaIds}
              alCambiar={manejarCambioMaterias}
              deshabilitado={cargando}
            />
          </div>

          {/* Footer de Acciones */}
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
              type="submit"
              className="btn btn-primary btn-with-icon"
              disabled={cargando}
            >
              {cargando ? (
                <span>Guardando...</span>
              ) : (
                <>
                  <CheckCircle2 size={18} />
                  <span>{estaEditando ? 'Actualizar Estudiante' : 'Completar Registro'}</span>
                </>
              )}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}
