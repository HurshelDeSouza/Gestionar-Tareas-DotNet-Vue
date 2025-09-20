import axios from 'axios'

const API_BASE_URL = 'http://localhost:5215/api'

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json'
  }
})

// Interceptor para manejar errores
api.interceptors.response.use(
  response => response,
  error => {
    console.error('API Error:', error.response?.data || error.message)
    return Promise.reject(error)
  }
)

export const taskService = {
  // Obtener todas las tareas con filtros y paginación
  async getTasks(params = {}) {
    try {
      const response = await api.get('/tasks', { params })
      return response.data
    } catch (error) {
      throw new Error(error.response?.data?.message || 'Error al obtener las tareas')
    }
  },

  // Obtener una tarea por ID
  async getTask(id) {
    try {
      const response = await api.get(`/tasks/${id}`)
      return response.data
    } catch (error) {
      throw new Error(error.response?.data?.message || 'Error al obtener la tarea')
    }
  },

  // Crear una nueva tarea
  async createTask(taskData) {
    try {
      const response = await api.post('/tasks', taskData)
      return response.data
    } catch (error) {
      throw new Error(error.response?.data?.message || 'Error al crear la tarea')
    }
  },

  // Actualizar una tarea
  async updateTask(id, taskData) {
    try {
      const response = await api.put(`/tasks/${id}`, taskData)
      return response.data
    } catch (error) {
      throw new Error(error.response?.data?.message || 'Error al actualizar la tarea')
    }
  },

  // Eliminar una tarea
  async deleteTask(id) {
    try {
      const response = await api.delete(`/tasks/${id}`)
      return response.data
    } catch (error) {
      throw new Error(error.response?.data?.message || 'Error al eliminar la tarea')
    }
  }
}

export default taskService