<template>
  <div class="tasks-view">
    <h2>Gestión de Tareas</h2>
    
    <!-- Filtros y controles -->
    <div class="filters-section">
      <div class="search-group">
        <input 
          v-model="searchQuery" 
          type="text" 
          placeholder="Buscar tareas..."
          class="search-input"
          @keyup.enter="applyFilters"
        >
        <button @click="applyFilters" class="btn btn-primary">Buscar</button>
      </div>

      <div class="filter-controls">
        <select v-model="selectedEstado" class="filter-select">
          <option value="">Todos los estados</option>
          <option value="pendiente">Pendiente</option>
          <option value="en_progreso">En Progreso</option>
          <option value="completada">Completada</option>
        </select>

        <select v-model="selectedPrioridad" class="filter-select">
          <option value="">Todas las prioridades</option>
          <option value="baja">Baja</option>
          <option value="media">Media</option>
          <option value="alta">Alta</option>
        </select>

        <select v-model="itemsPerPage" class="filter-select" @change="applyFilters">
          <option value="5">5 por página</option>
          <option value="10">10 por página</option>
          <option value="15">15 por página</option>
          <option value="20">20 por página</option>
        </select>

        <button @click="applyFilters" class="btn btn-secondary">Filtrar</button>
        <button @click="clearFilters" class="btn btn-outline">Limpiar</button>
        <button @click="showCreateModal" class="btn btn-success">Nueva Tarea</button>
      </div>
    </div>

    <!-- Loading -->
    <div v-if="taskStore.isLoading" class="loading">
      Cargando tareas...
    </div>

    <!-- Error -->
    <div v-if="taskStore.hasError" class="error">
      {{ taskStore.error }}
      <button @click="taskStore.clearError" class="btn btn-sm">×</button>
    </div>

    <!-- Lista de tareas -->
    <div v-if="!taskStore.isLoading" class="tasks-grid">
      <div v-if="taskStore.tasks.length === 0" class="no-tasks">
        No hay tareas que mostrar
      </div>
      
      <TaskCard 
        v-for="task in taskStore.tasks" 
        :key="task.id"
        :task="task"
        @edit="editTask"
        @delete="confirmDelete"
      />
    </div>

    <!-- Paginación -->
    <div v-if="taskStore.pagination.totalPages > 1" class="pagination">
      <button 
        v-if="taskStore.pagination.hasPrev"
        @click="goToPage(taskStore.pagination.currentPage - 1)"
        class="pagination-btn"
      >
        « Anterior
      </button>
      
      <span class="pagination-info">
        Página {{ taskStore.pagination.currentPage }} de {{ taskStore.pagination.totalPages }}
      </span>
      
      <button 
        v-if="taskStore.pagination.hasNext"
        @click="goToPage(taskStore.pagination.currentPage + 1)"
        class="pagination-btn"
      >
        Siguiente »
      </button>
    </div>

    <!-- Modal de crear/editar tarea -->
    <TaskModal 
      v-if="showModal"
      :task="selectedTask"
      @close="closeModal"
      @save="saveTask"
    />

    <!-- Modal de confirmación de eliminación -->
    <ConfirmModal
      v-if="showConfirmModal"
      :message="`¿Está seguro de que desea eliminar la tarea '${taskToDelete?.titulo}'?`"
      @confirm="deleteTask"
      @cancel="closeConfirmModal"
    />
  </div>
</template>

<script>
import { ref, onMounted, computed } from 'vue'
import { useTaskStore } from '../stores/taskStore'
import TaskCard from '../components/TaskCard.vue'
import TaskModal from '../components/TaskModal.vue'
import ConfirmModal from '../components/ConfirmModal.vue'

export default {
  name: 'TasksView',
  components: {
    TaskCard,
    TaskModal,
    ConfirmModal
  },
  setup() {
    const taskStore = useTaskStore()
    
    // Estado reactivo
    const searchQuery = ref('')
    const selectedEstado = ref('')
    const selectedPrioridad = ref('')
    const itemsPerPage = ref(5)
    const showModal = ref(false)
    const showConfirmModal = ref(false)
    const selectedTask = ref(null)
    const taskToDelete = ref(null)

    // Métodos
    const applyFilters = async () => {
      const filters = {
        search: searchQuery.value,
        estado: selectedEstado.value,
        prioridad: selectedPrioridad.value,
        perPage: parseInt(itemsPerPage.value),
        page: 1
      }
      
      try {
        await taskStore.loadTasks(filters)
      } catch (error) {
        console.error('Error applying filters:', error)
      }
    }

    const clearFilters = async () => {
      searchQuery.value = ''
      selectedEstado.value = ''
      selectedPrioridad.value = ''
      itemsPerPage.value = 5
      
      taskStore.clearFilters()
      await taskStore.loadTasks()
    }

    const goToPage = async (page) => {
      const filters = {
        search: searchQuery.value,
        estado: selectedEstado.value,
        prioridad: selectedPrioridad.value,
        perPage: parseInt(itemsPerPage.value),
        page: page
      }
      
      await taskStore.loadTasks(filters)
    }

    const showCreateModal = () => {
      selectedTask.value = null
      showModal.value = true
    }

    const editTask = (task) => {
      selectedTask.value = task
      showModal.value = true
    }

    const closeModal = () => {
      showModal.value = false
      selectedTask.value = null
    }

    const saveTask = async (taskData) => {
      try {
        if (selectedTask.value) {
          await taskStore.updateTask(selectedTask.value.id, taskData)
        } else {
          await taskStore.createTask(taskData)
        }
        closeModal()
      } catch (error) {
        console.error('Error saving task:', error)
      }
    }

    const confirmDelete = (task) => {
      taskToDelete.value = task
      showConfirmModal.value = true
    }

    const deleteTask = async () => {
      if (taskToDelete.value) {
        try {
          await taskStore.deleteTask(taskToDelete.value.id)
          closeConfirmModal()
        } catch (error) {
          console.error('Error deleting task:', error)
        }
      }
    }

    const closeConfirmModal = () => {
      showConfirmModal.value = false
      taskToDelete.value = null
    }

    // Cargar tareas al montar el componente
    onMounted(async () => {
      await taskStore.loadTasks()
    })

    return {
      taskStore,
      searchQuery,
      selectedEstado,
      selectedPrioridad,
      itemsPerPage,
      showModal,
      showConfirmModal,
      selectedTask,
      taskToDelete,
      applyFilters,
      clearFilters,
      goToPage,
      showCreateModal,
      editTask,
      closeModal,
      saveTask,
      confirmDelete,
      deleteTask,
      closeConfirmModal
    }
  }
}
</script>

<style scoped>
.tasks-view {
  max-width: 1200px;
  margin: 0 auto;
}

.filters-section {
  background: white;
  padding: 1.5rem;
  border-radius: 8px;
  box-shadow: 0 2px 4px rgba(0,0,0,0.1);
  margin-bottom: 2rem;
}

.search-group {
  display: flex;
  gap: 0.5rem;
  margin-bottom: 1rem;
  align-items: center;
}

.search-input {
  flex: 1;
  padding: 0.5rem;
  border: 1px solid #ddd;
  border-radius: 4px;
  font-size: 14px;
}

.filter-controls {
  display: flex;
  gap: 0.5rem;
  flex-wrap: wrap;
  align-items: center;
}

.filter-select {
  padding: 0.5rem;
  border: 1px solid #ddd;
  border-radius: 4px;
  font-size: 14px;
}

.btn {
  padding: 0.5rem 1rem;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-size: 14px;
  transition: background-color 0.3s;
}

.btn-primary {
  background-color: #007bff;
  color: white;
}

.btn-secondary {
  background-color: #6c757d;
  color: white;
}

.btn-success {
  background-color: #28a745;
  color: white;
}

.btn-outline {
  background-color: transparent;
  color: #6c757d;
  border: 1px solid #6c757d;
}

.btn:hover {
  opacity: 0.9;
}

.loading, .error {
  text-align: center;
  padding: 2rem;
  background: white;
  border-radius: 8px;
  box-shadow: 0 2px 4px rgba(0,0,0,0.1);
}

.error {
  background-color: #f8d7da;
  color: #721c24;
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.tasks-grid {
  display: grid;
  gap: 1rem;
}

.no-tasks {
  text-align: center;
  padding: 3rem;
  color: #6c757d;
  background: white;
  border-radius: 8px;
  box-shadow: 0 2px 4px rgba(0,0,0,0.1);
}

.pagination {
  display: flex;
  justify-content: center;
  align-items: center;
  gap: 1rem;
  margin-top: 2rem;
  padding: 1rem;
}

.pagination-btn {
  padding: 0.5rem 1rem;
  border: 1px solid #007bff;
  background-color: white;
  color: #007bff;
  border-radius: 4px;
  cursor: pointer;
  transition: all 0.3s ease;
}

.pagination-btn:hover {
  background-color: #007bff;
  color: white;
}

.pagination-info {
  color: #6c757d;
  font-size: 0.9rem;
}

@media (max-width: 768px) {
  .filter-controls {
    flex-direction: column;
    align-items: stretch;
  }
  
  .filter-select, .btn {
    width: 100%;
  }
  
  .search-group {
    flex-direction: column;
  }
}
</style>