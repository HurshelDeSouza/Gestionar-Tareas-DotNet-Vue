import { defineStore } from 'pinia'
import { taskService } from '../services/taskService'

export const useTaskStore = defineStore('tasks', {
  state: () => ({
    tasks: [],
    currentTask: null,
    pagination: {
      totalItems: 0,
      totalPages: 0,
      currentPage: 1,
      perPage: 5,
      hasNext: false,
      hasPrev: false
    },
    filters: {
      estado: '',
      prioridad: '',
      search: '',
      page: 1,
      perPage: 5
    },
    loading: false,
    error: null
  }),

  getters: {
    isLoading: (state) => state.loading,
    hasError: (state) => !!state.error,
    taskCount: (state) => state.tasks.length,
    pendingTasks: (state) => state.tasks.filter(task => task.estado === 'pendiente'),
    completedTasks: (state) => state.tasks.filter(task => task.estado === 'completada')
  },

  actions: {
    // Cargar tareas con filtros
    async loadTasks(params = {}) {
      this.loading = true
      this.error = null
      
      try {
        const queryParams = { ...this.filters, ...params }
        const response = await taskService.getTasks(queryParams)
        
        this.tasks = response.items || []
        this.pagination = response.pagination || {}
        this.filters = { ...this.filters, ...params }
        
        return response
      } catch (error) {
        this.error = error.message
        console.error('Error loading tasks:', error)
        throw error
      } finally {
        this.loading = false
      }
    },

    // Obtener una tarea específica
    async fetchTask(id) {
      this.loading = true
      this.error = null
      
      try {
        const task = await taskService.getTask(id)
        this.currentTask = task
        return task
      } catch (error) {
        this.error = error.message
        console.error('Error fetching task:', error)
        throw error
      } finally {
        this.loading = false
      }
    },

    // Crear nueva tarea
    async createTask(taskData) {
      this.loading = true
      this.error = null
      
      try {
        const newTask = await taskService.createTask(taskData)
        
        // Recargar la lista de tareas
        await this.loadTasks()
        
        return newTask
      } catch (error) {
        this.error = error.message
        console.error('Error creating task:', error)
        throw error
      } finally {
        this.loading = false
      }
    },

    // Actualizar tarea
    async updateTask(id, taskData) {
      this.loading = true
      this.error = null
      
      try {
        const updatedTask = await taskService.updateTask(id, taskData)
        
        // Actualizar la tarea en el estado local
        const index = this.tasks.findIndex(task => task.id === id)
        if (index !== -1) {
          this.tasks[index] = updatedTask
        }
        
        // Si es la tarea actual, actualizarla también
        if (this.currentTask && this.currentTask.id === id) {
          this.currentTask = updatedTask
        }
        
        return updatedTask
      } catch (error) {
        this.error = error.message
        console.error('Error updating task:', error)
        throw error
      } finally {
        this.loading = false
      }
    },

    // Eliminar tarea
    async deleteTask(id) {
      this.loading = true
      this.error = null
      
      try {
        await taskService.deleteTask(id)
        
        // Remover la tarea del estado local
        this.tasks = this.tasks.filter(task => task.id !== id)
        
        // Si era la tarea actual, limpiarla
        if (this.currentTask && this.currentTask.id === id) {
          this.currentTask = null
        }
        
        // Recargar la lista para actualizar la paginación
        await this.loadTasks()
        
        return true
      } catch (error) {
        this.error = error.message
        console.error('Error deleting task:', error)
        throw error
      } finally {
        this.loading = false
      }
    },

    // Actualizar filtros
    updateFilters(newFilters) {
      this.filters = { ...this.filters, ...newFilters }
    },

    // Limpiar filtros
    clearFilters() {
      this.filters = {
        estado: '',
        prioridad: '',
        search: '',
        page: 1,
        perPage: 5
      }
    },

    // Limpiar error
    clearError() {
      this.error = null
    },

    // Limpiar tarea actual
    clearCurrentTask() {
      this.currentTask = null
    }
  }
})