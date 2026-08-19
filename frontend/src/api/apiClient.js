const API_BASE = '/api';

/**
 * Función genérica para realizar peticiones HTTP a la API REST.
 */
async function realizarPeticion(endpoint, opciones = {}) {
  const url = `${API_BASE}${endpoint}`;
  const configuracion = {
    headers: {
      'Content-Type': 'application/json',
      ...opciones.headers,
    },
    ...opciones,
  };

  try {
    const respuesta = await fetch(url, configuracion);
    const resultado = await respuesta.json().catch(() => null);

    if (!respuesta.ok) {
      const mensajeError = resultado?.mensaje || 
        (resultado?.errores && resultado.errores.length > 0 ? resultado.errores[0] : `Error HTTP ${respuesta.status}`);
      const error = new Error(mensajeError);
      error.status = respuesta.status;
      error.data = resultado;
      throw error;
    }

    return resultado?.datos ?? resultado;
  } catch (error) {
    if (!error.status) {
      // Error de conexión con el backend
      throw new Error(`No se pudo conectar con el servidor backend (${error.message}). Asegúrate de que la API de .NET Core esté en ejecución.`);
    }
    throw error;
  }
}

export const clienteApi = {
  // Estudiantes
  obtenerEstudiantes: () => realizarPeticion('/estudiantes'),
  obtenerEstudiantePorId: (id) => realizarPeticion(`/estudiantes/${id}`),
  crearEstudiante: (datosEstudiante) => realizarPeticion('/estudiantes', {
    method: 'POST',
    body: JSON.stringify(datosEstudiante),
  }),
  actualizarEstudiante: (id, datosEstudiante) => realizarPeticion(`/estudiantes/${id}`, {
    method: 'PUT',
    body: JSON.stringify(datosEstudiante),
  }),
  eliminarEstudiante: (id) => realizarPeticion(`/estudiantes/${id}`, {
    method: 'DELETE',
  }),
  obtenerCompanerosEstudiante: (id) => realizarPeticion(`/estudiantes/${id}/companeros`),

  // Materias y Profesores
  obtenerMaterias: () => realizarPeticion('/materias'),
  obtenerProfesores: () => realizarPeticion('/profesores'),
};
