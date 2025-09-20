# Sistema de Gestión de Tareas - .NET + Vue.js

Una aplicación web completa para gestionar tareas con funcionalidades CRUD, filtros, búsqueda y paginación, desarrollada con .NET Core Web API y Vue.js.

## 📋 Descripción

Esta aplicación permite gestionar tareas de manera eficiente con las siguientes características:
- ✅ Crear, leer, actualizar y eliminar tareas (CRUD completo)
- ✅ Filtrado por estado (`pendiente`, `en_progreso`, `completada`) y prioridad (`baja`, `media`, `alta`)
- ✅ Búsqueda por texto en título y descripción
- ✅ Paginación de resultados
- ✅ Interfaz web moderna y responsiva
- ✅ API REST completa con documentación Swagger
- ✅ Validación de datos en frontend y backend
- ✅ Persistencia en base de datos SQLite

## 🛠️ Tecnologías Utilizadas

### Backend (.NET Core)
- **ASP.NET Core Web API 9.0**: Framework web para APIs REST
- **Entity Framework Core**: ORM para manejo de base de datos
- **SQLite**: Base de datos ligera y sin configuración
- **Swagger/OpenAPI**: Documentación automática de la API
- **Data Annotations**: Validación de modelos

### Frontend (Vue.js)
- **Vue.js 3**: Framework progresivo de JavaScript
- **Vue Router**: Enrutamiento del lado del cliente
- **Pinia**: Gestión de estado moderna para Vue
- **Axios**: Cliente HTTP para consumir la API
- **Vite**: Herramienta de construcción rápida

## 📁 Estructura del Proyecto

```
TaskManager-DotNet-Vue/
├── Backend/
│   └── TaskManagerAPI/
│       ├── Controllers/
│       │   └── TasksController.cs      # Controlador CRUD de tareas
│       ├── Data/
│       │   └── TaskDbContext.cs        # Contexto de Entity Framework
│       ├── DTOs/
│       │   └── TaskDto.cs              # Data Transfer Objects
│       ├── Models/
│       │   └── TaskModel.cs            # Modelo de datos Task
│       ├── Program.cs                  # Configuración de la aplicación
│       └── appsettings.json           # Configuración
├── Frontend/
│   └── task-manager-vue/
│       ├── src/
│       │   ├── components/
│       │   │   ├── TaskCard.vue        # Componente de tarjeta de tarea
│       │   │   ├── TaskModal.vue       # Modal crear/editar tarea
│       │   │   └── ConfirmModal.vue    # Modal de confirmación
│       │   ├── services/
│       │   │   └── taskService.js      # Servicio API
│       │   ├── stores/
│       │   │   └── taskStore.js        # Store de Pinia
│       │   ├── views/
│       │   │   └── TasksView.vue       # Vista principal
│       │   ├── router/
│       │   │   └── index.js            # Configuración de rutas
│       │   ├── App.vue                 # Componente raíz
│       │   ├── main.js                 # Punto de entrada
│       │   └── style.css               # Estilos globales
│       ├── index.html                  # HTML principal
│       ├── package.json                # Dependencias Node.js
│       └── vite.config.js             # Configuración Vite
└── README.md                          # Este archivo
```

## 🚀 Instalación y Ejecución

### Prerrequisitos
- **.NET 9.0 SDK** o superior
- **Node.js 18+** y **npm** (para el frontend)
- **Git** (opcional)

### Backend (.NET API)

1. **Navegar al directorio del backend**
   ```bash
   cd TaskManager-DotNet-Vue/Backend/TaskManagerAPI
   ```

2. **Restaurar dependencias**
   ```bash
   dotnet restore
   ```

3. **Ejecutar la aplicación**
   ```bash
   dotnet run
   ```

4. **Verificar que esté funcionando**
   - API: https://localhost:7000/api/tasks
   - Swagger UI: https://localhost:7000/swagger

### Frontend (Vue.js)

1. **Navegar al directorio del frontend**
   ```bash
   cd TaskManager-DotNet-Vue/Frontend/task-manager-vue
   ```

2. **Instalar dependencias**
   ```bash
   npm install
   ```

3. **Ejecutar en modo desarrollo**
   ```bash
   npm run dev
   ```

4. **Acceder a la aplicación**
   - Frontend: http://localhost:3000

## 📖 Uso de la Aplicación

### Interfaz Web
1. Abre http://localhost:3000 en tu navegador
2. Usa el botón "Nueva Tarea" para crear tareas
3. Utiliza los filtros para buscar tareas específicas:
   - **Estado**: Pendiente, En Progreso, Completada
   - **Prioridad**: Baja, Media, Alta
   - **Búsqueda**: Por texto en título/descripción
4. Haz clic en "Editar" o "Eliminar" para modificar tareas
5. Usa la paginación para navegar entre páginas de resultados

### API REST

#### Endpoints Principales

##### 1. Listar Tareas
```http
GET /api/tasks?estado=pendiente&prioridad=alta&search=texto&page=1&perPage=5
```

##### 2. Crear Tarea
```http
POST /api/tasks
Content-Type: application/json

{
  "titulo": "Mi nueva tarea",
  "descripcion": "Descripción detallada",
  "estado": "pendiente",
  "prioridad": "media",
  "fechaVencimiento": "2025-12-31T23:59:00"
}
```

##### 3. Obtener Tarea Específica
```http
GET /api/tasks/{id}
```

##### 4. Actualizar Tarea
```http
PUT /api/tasks/{id}
Content-Type: application/json

{
  "titulo": "Título actualizado",
  "estado": "completada"
}
```

##### 5. Eliminar Tarea
```http
DELETE /api/tasks/{id}
```

## 🗄️ Base de Datos

La aplicación utiliza **SQLite** como base de datos, que se crea automáticamente al iniciar la API. El archivo `tasks.db` se genera en el directorio del proyecto backend.

### Estructura de la Tabla `tasks`
- `Id`: Identificador único (autoincremental)
- `Titulo`: Título de la tarea (obligatorio, máx. 100 caracteres)
- `Descripcion`: Descripción detallada (obligatoria, máx. 500 caracteres)
- `Estado`: Estado actual (`pendiente`, `en_progreso`, `completada`)
- `Prioridad`: Nivel de prioridad (`baja`, `media`, `alta`)
- `FechaCreacion`: Fecha de creación automática
- `FechaVencimiento`: Fecha límite opcional

## ✅ Características Implementadas

### Backend
- ✅ API REST completa con operaciones CRUD
- ✅ Filtrado por estado, prioridad y búsqueda de texto
- ✅ Paginación de resultados
- ✅ Validación de datos con Data Annotations
- ✅ Manejo de errores con respuestas HTTP apropiadas
- ✅ Documentación automática con Swagger/OpenAPI
- ✅ CORS configurado para el frontend
- ✅ Entity Framework con SQLite

### Frontend
- ✅ Interfaz moderna y responsiva con Vue.js 3
- ✅ Gestión de estado con Pinia
- ✅ Componentes reutilizables (TaskCard, TaskModal, ConfirmModal)
- ✅ Validación de formularios en tiempo real
- ✅ Filtros y búsqueda interactivos
- ✅ Paginación funcional
- ✅ Confirmación antes de eliminar
- ✅ Manejo de errores y estados de carga
- ✅ Diseño responsive para móviles

## 🔧 Configuración

### Backend
- **Puerto**: 7000 (HTTPS) / 5000 (HTTP)
- **Base de datos**: SQLite (`tasks.db`)
- **CORS**: Configurado para localhost:3000 y localhost:5173

### Frontend
- **Puerto**: 3000
- **Proxy API**: Configurado para https://localhost:7000
- **Build**: Vite para desarrollo y producción

## 🐛 Solución de Problemas

### Error de CORS
Si encuentras errores de CORS, verifica que:
1. El backend esté ejecutándose en https://localhost:7000
2. El frontend esté ejecutándose en http://localhost:3000
3. La configuración de CORS en `Program.cs` incluya el puerto correcto

### Error de conexión a la API
1. Verifica que el backend esté ejecutándose
2. Comprueba la URL de la API en `taskService.js`
3. Revisa la configuración del proxy en `vite.config.js`

### Base de datos no se crea
1. Verifica que tengas permisos de escritura en el directorio
2. Comprueba que Entity Framework esté correctamente configurado
3. Revisa los logs de la aplicación para errores específicos

## 🤝 Desarrollo

### Agregar nuevas funcionalidades

#### Backend
1. Modifica el modelo en `Models/TaskModel.cs`
2. Actualiza los DTOs en `DTOs/TaskDto.cs`
3. Ejecuta migraciones si es necesario
4. Actualiza el controlador en `Controllers/TasksController.cs`

#### Frontend
1. Actualiza el servicio en `services/taskService.js`
2. Modifica el store en `stores/taskStore.js`
3. Actualiza los componentes según sea necesario
4. Agrega validaciones en los formularios

## 📄 Licencia

Este proyecto es de código abierto y está disponible bajo la [Licencia MIT](LICENSE).

---

**Desarrollado con ❤️ usando .NET Core y Vue.js**

## 🚀 Próximas Mejoras

- [ ] Autenticación y autorización de usuarios
- [ ] Notificaciones en tiempo real
- [ ] Exportación de tareas a PDF/Excel
- [ ] Categorías y etiquetas para tareas
- [ ] Dashboard con estadísticas
- [ ] Modo oscuro
- [ ] PWA (Progressive Web App)
- [ ] Tests unitarios y de integración