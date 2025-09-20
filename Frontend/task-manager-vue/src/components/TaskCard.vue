<template>
  <div class="task-card">
    <div class="task-header">
      <h3 class="task-title">{{ task.titulo }}</h3>
      <div class="task-actions">
        <button @click="$emit('edit', task)" class="btn btn-edit">Editar</button>
        <button @click="$emit('delete', task)" class="btn btn-delete">Eliminar</button>
      </div>
    </div>
    
    <p class="task-description">{{ task.descripcion }}</p>
    
    <div class="task-meta">
      <span :class="['task-status', `status-${task.estado}`]">
        {{ formatStatus(task.estado) }}
      </span>
      <span :class="['task-priority', `priority-${task.prioridad}`]">
        {{ formatPriority(task.prioridad) }}
      </span>
      <span v-if="task.fechaVencimiento" class="task-due-date">
        Vence: {{ formatDate(task.fechaVencimiento) }}
      </span>
    </div>
  </div>
</template>

<script>
export default {
  name: 'TaskCard',
  props: {
    task: {
      type: Object,
      required: true
    }
  },
  emits: ['edit', 'delete'],
  methods: {
    formatStatus(status) {
      const statusMap = {
        'pendiente': 'Pendiente',
        'en_progreso': 'En Progreso',
        'completada': 'Completada'
      }
      return statusMap[status] || status
    },
    
    formatPriority(priority) {
      const priorityMap = {
        'baja': 'Baja',
        'media': 'Media',
        'alta': 'Alta'
      }
      return priorityMap[priority] || priority
    },
    
    formatDate(dateString) {
      if (!dateString) return ''
      
      const date = new Date(dateString)
      return date.toLocaleString('es-ES', {
        year: 'numeric',
        month: '2-digit',
        day: '2-digit',
        hour: '2-digit',
        minute: '2-digit'
      })
    }
  }
}
</script>

<style scoped>
.task-card {
  background-color: white;
  border-radius: 8px;
  padding: 1.5rem;
  box-shadow: 0 2px 4px rgba(0,0,0,0.1);
  transition: box-shadow 0.3s ease;
}

.task-card:hover {
  box-shadow: 0 4px 8px rgba(0,0,0,0.15);
}

.task-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  margin-bottom: 1rem;
  gap: 1rem;
}

.task-title {
  font-weight: bold;
  font-size: 1.1rem;
  margin: 0;
  color: #2c3e50;
  flex: 1;
}

.task-actions {
  display: flex;
  gap: 0.5rem;
  flex-shrink: 0;
}

.btn {
  padding: 0.25rem 0.75rem;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-size: 0.875rem;
  transition: background-color 0.3s;
}

.btn-edit {
  background-color: #007bff;
  color: white;
}

.btn-edit:hover {
  background-color: #0056b3;
}

.btn-delete {
  background-color: #dc3545;
  color: white;
}

.btn-delete:hover {
  background-color: #c82333;
}

.task-description {
  margin-bottom: 1rem;
  color: #6c757d;
  line-height: 1.5;
}

.task-meta {
  display: flex;
  gap: 0.75rem;
  flex-wrap: wrap;
  align-items: center;
}

.task-status,
.task-priority {
  padding: 0.25rem 0.5rem;
  border-radius: 4px;
  font-size: 0.75rem;
  font-weight: 500;
  text-transform: uppercase;
}

/* Estados */
.status-pendiente {
  background-color: #fff3cd;
  color: #856404;
}

.status-en_progreso {
  background-color: #cce5ff;
  color: #004085;
}

.status-completada {
  background-color: #d4edda;
  color: #155724;
}

/* Prioridades */
.priority-baja {
  background-color: #d4edda;
  color: #155724;
}

.priority-media {
  background-color: #fff3cd;
  color: #856404;
}

.priority-alta {
  background-color: #f8d7da;
  color: #721c24;
}

.task-due-date {
  font-size: 0.875rem;
  color: #6c757d;
  font-style: italic;
}

@media (max-width: 768px) {
  .task-header {
    flex-direction: column;
    align-items: flex-start;
  }
  
  .task-actions {
    width: 100%;
    justify-content: flex-end;
  }
  
  .task-meta {
    flex-direction: column;
    align-items: flex-start;
    gap: 0.5rem;
  }
}
</style>