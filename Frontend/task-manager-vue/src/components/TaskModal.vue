<template>
  <div class="modal-overlay">
    <div class="modal-content">
      <div class="modal-header">
        <h2>{{ isEditing ? 'Editar Tarea' : 'Nueva Tarea' }}</h2>
        <button @click="closeModal" class="close-btn">&times;</button>
      </div>
      
      <form @submit.prevent="handleSubmit" class="task-form">
        <div class="form-group">
          <label for="titulo">Título:</label>
          <input 
            id="titulo"
            v-model="formData.titulo" 
            type="text" 
            required 
            maxlength="100"
            :class="{ 'error': errors.titulo }"
          >
          <span v-if="errors.titulo" class="error-message">{{ errors.titulo }}</span>
        </div>
        
        <div class="form-group">
          <label for="descripcion">Descripción:</label>
          <textarea 
            id="descripcion"
            v-model="formData.descripcion" 
            required 
            maxlength="500"
            rows="4"
            :class="{ 'error': errors.descripcion }"
          ></textarea>
          <span v-if="errors.descripcion" class="error-message">{{ errors.descripcion }}</span>
        </div>
        
        <div class="form-group">
          <label for="estado">Estado:</label>
          <select id="estado" v-model="formData.estado" required>
            <option value="pendiente">Pendiente</option>
            <option value="en_progreso">En Progreso</option>
            <option value="completada">Completada</option>
          </select>
        </div>
        
        <div class="form-group">
          <label for="prioridad">Prioridad:</label>
          <select id="prioridad" v-model="formData.prioridad" required>
            <option value="baja">Baja</option>
            <option value="media">Media</option>
            <option value="alta">Alta</option>
          </select>
        </div>
        
        <div class="form-group">
          <label for="fechaVencimiento">Fecha de Vencimiento:</label>
          <input 
            id="fechaVencimiento"
            v-model="formData.fechaVencimiento" 
            type="datetime-local"
            :min="minDateTime"
            :class="{ 'error': errors.fechaVencimiento }"
          >
          <span v-if="errors.fechaVencimiento" class="error-message">{{ errors.fechaVencimiento }}</span>
        </div>
        
        <div class="form-actions">
          <button type="button" @click="closeModal" class="btn btn-secondary">
            Cancelar
          </button>
          <button type="submit" class="btn btn-primary" :disabled="isSubmitting">
            {{ isSubmitting ? 'Guardando...' : 'Guardar' }}
          </button>
        </div>
      </form>
    </div>
  </div>
</template>

<script>
import { ref, computed, onMounted, watch } from 'vue'

export default {
  name: 'TaskModal',
  props: {
    task: {
      type: Object,
      default: null
    }
  },
  emits: ['close', 'save'],
  setup(props, { emit }) {
    const formData = ref({
      titulo: '',
      descripcion: '',
      estado: 'pendiente',
      prioridad: 'baja',
      fechaVencimiento: ''
    })
    
    const errors = ref({})
    const isSubmitting = ref(false)
    
    const isEditing = computed(() => !!props.task)
    
    const minDateTime = computed(() => {
      const now = new Date()
      return now.toISOString().slice(0, 16)
    })
    
    // Inicializar formulario
    const initializeForm = () => {
      if (props.task) {
        formData.value = {
          titulo: props.task.titulo || '',
          descripcion: props.task.descripcion || '',
          estado: props.task.estado || 'pendiente',
          prioridad: props.task.prioridad || 'baja',
          fechaVencimiento: props.task.fechaVencimiento 
            ? new Date(props.task.fechaVencimiento).toISOString().slice(0, 16)
            : ''
        }
      } else {
        formData.value = {
          titulo: '',
          descripcion: '',
          estado: 'pendiente',
          prioridad: 'baja',
          fechaVencimiento: ''
        }
      }
      errors.value = {}
    }
    
    // Validar formulario
    const validateForm = () => {
      errors.value = {}
      
      if (!formData.value.titulo.trim()) {
        errors.value.titulo = 'El título es obligatorio'
      } else if (formData.value.titulo.length > 100) {
        errors.value.titulo = 'El título no puede exceder 100 caracteres'
      }
      
      if (!formData.value.descripcion.trim()) {
        errors.value.descripcion = 'La descripción es obligatoria'
      } else if (formData.value.descripcion.length > 500) {
        errors.value.descripcion = 'La descripción no puede exceder 500 caracteres'
      }
      
      if (formData.value.fechaVencimiento) {
        const fechaSeleccionada = new Date(formData.value.fechaVencimiento)
        const ahora = new Date()
        
        if (fechaSeleccionada < ahora) {
          errors.value.fechaVencimiento = 'La fecha de vencimiento debe ser futura'
        }
      }
      
      return Object.keys(errors.value).length === 0
    }
    
    // Manejar envío del formulario
    const handleSubmit = async () => {
      if (!validateForm()) {
        return
      }
      
      isSubmitting.value = true
      
      try {
        const taskData = {
          titulo: formData.value.titulo.trim(),
          descripcion: formData.value.descripcion.trim(),
          estado: formData.value.estado,
          prioridad: formData.value.prioridad,
          fechaVencimiento: formData.value.fechaVencimiento || null
        }
        
        emit('save', taskData)
      } catch (error) {
        console.error('Error submitting form:', error)
      } finally {
        isSubmitting.value = false
      }
    }
    
    // Cerrar modal
    const closeModal = () => {
      emit('close')
    }
    
    // Watchers
    watch(() => props.task, () => {
      initializeForm()
    }, { immediate: true })
    
    // Lifecycle
    onMounted(() => {
      initializeForm()
    })
    
    return {
      formData,
      errors,
      isSubmitting,
      isEditing,
      minDateTime,
      handleSubmit,
      closeModal,
      validateForm
    }
  }
}
</script>

<style scoped>
.modal-overlay {
  position: fixed;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  background-color: rgba(0, 0, 0, 0.5);
  display: flex;
  justify-content: center;
  align-items: center;
  z-index: 1000;
}

.modal-content {
  background-color: white;
  border-radius: 8px;
  width: 90%;
  max-width: 500px;
  max-height: 90vh;
  overflow-y: auto;
  box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
}

.modal-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 1.5rem;
  border-bottom: 1px solid #e9ecef;
}

.modal-header h2 {
  margin: 0;
  color: #2c3e50;
}

.close-btn {
  background: none;
  border: none;
  font-size: 1.5rem;
  cursor: pointer;
  color: #6c757d;
  padding: 0;
  width: 30px;
  height: 30px;
  display: flex;
  align-items: center;
  justify-content: center;
}

.close-btn:hover {
  color: #495057;
}

.task-form {
  padding: 1.5rem;
}

.form-group {
  margin-bottom: 1.5rem;
}

.form-group label {
  display: block;
  margin-bottom: 0.5rem;
  font-weight: 500;
  color: #495057;
}

.form-group input,
.form-group select,
.form-group textarea {
  width: 100%;
  padding: 0.75rem;
  border: 1px solid #ced4da;
  border-radius: 4px;
  font-size: 1rem;
  transition: border-color 0.3s;
}

.form-group input:focus,
.form-group select:focus,
.form-group textarea:focus {
  outline: none;
  border-color: #007bff;
  box-shadow: 0 0 0 0.2rem rgba(0, 123, 255, 0.25);
}

.form-group input.error,
.form-group textarea.error {
  border-color: #dc3545;
}

.form-group textarea {
  resize: vertical;
  min-height: 100px;
}

.error-message {
  color: #dc3545;
  font-size: 0.875rem;
  margin-top: 0.25rem;
  display: block;
}

.form-actions {
  display: flex;
  justify-content: flex-end;
  gap: 1rem;
  margin-top: 2rem;
  padding-top: 1rem;
  border-top: 1px solid #e9ecef;
}

.btn {
  padding: 0.75rem 1.5rem;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-size: 1rem;
  transition: background-color 0.3s;
}

.btn:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

.btn-primary {
  background-color: #007bff;
  color: white;
}

.btn-primary:hover:not(:disabled) {
  background-color: #0056b3;
}

.btn-secondary {
  background-color: #6c757d;
  color: white;
}

.btn-secondary:hover {
  background-color: #545b62;
}

@media (max-width: 768px) {
  .modal-content {
    width: 95%;
    margin: 1rem;
  }
  
  .form-actions {
    flex-direction: column;
  }
  
  .btn {
    width: 100%;
  }
}
</style>