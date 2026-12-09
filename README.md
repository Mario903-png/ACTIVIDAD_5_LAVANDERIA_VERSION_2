# LavanderiaAppV2

## Nombre del proyecto
ACTIVIDAD 5 – SISTEMA DE GESTIÓN DE LAVANDERÍA – VERSIÓN 2

Nombre técnico: **LavanderiaAppV2**

## Descripción
Aplicación de consola para la gestión de una lavandería. Permite administrar clientes y órdenes de lavado, incluyendo el registro, consulta, actualización y eliminación de ambos, así como el cambio de estado de las órdenes y la visualización del historial de órdenes por cliente.

## Objetivo
Proveer una segunda versión independiente del sistema académico de gestión de lavandería, con una arquitectura por capas, acceso a datos mediante Entity Framework Core sobre SQLite y una interfaz de terminal construida con Spectre.Console.

## Tecnologías utilizadas
- C# 13 / .NET 10
- Entity Framework Core 10.0.0 (`Microsoft.EntityFrameworkCore`)
- Proveedor SQLite para Entity Framework Core 10.0.0 (`Microsoft.EntityFrameworkCore.Sqlite`)
- Inyección de dependencias y hosting (`Microsoft.Extensions.Hosting` 10.0.0)
- Interfaz de terminal (`Spectre.Console` 0.57.2)
- Base de datos: SQLite (archivo `lavanderia_v2.db`)

## Arquitectura
La solución sigue una arquitectura por capas con separación de responsabilidades:

1. **Database** – Configuración de Entity Framework Core: `LavanderiaDbContext` (DbContext), definición de entidades y relaciones, inicialización de la base de datos (`EnsureCreated`).
2. **Models** – Entidades del negocio: `Cliente`, `OrdenLavado` y el enum `EstadoOrden`.
3. **Repositories** – Acceso a datos: `ClienteRepository` y `OrdenRepository` con sus interfaces (`IClienteRepository`, `IOrdenRepository`). Implementan las operaciones CRUD sobre EF Core.
4. **Services** – Reglas de negocio y validaciones: `ClienteService` y `OrdenService` con sus interfaces. Coordinan los repositorios y aplican validaciones (campos obligatorios, teléfonos únicos, impedimento de eliminar clientes con órdenes, etc.).
5. **Screens** – Interfaz de usuario de terminal: `MainScreen`, `ClienteScreen` y `OrdenScreen` construidas con Spectre.Console (menús, tablas, formularios, mensajes de confirmación y error).

## Estructura de carpetas
```
ACTIVIDAD_5_LAVANDERIA_VERSION_2/
├── Database/
│   └── LavanderiaDbContext.cs
├── Models/
│   ├── Cliente.cs
│   └── OrdenLavado.cs   (EstadoOrden incluido en este archivo)
├── Repositories/
│   ├── ClienteRepository.cs
│   ├── IClienteRepository.cs
│   ├── OrdenRepository.cs
│   └── IOrdenRepository.cs
├── Services/
│   ├── ClienteService.cs
│   ├── IClienteService.cs
│   ├── OrdenService.cs
│   └── IOrdenService.cs
├── Screens/
│   ├── MainScreen.cs
│   ├── ClienteScreen.cs
│   └── OrdenScreen.cs
├── Program.cs
├── LavanderiaAppV2.csproj
└── README.md
```

## Entidades y relaciones
- **Cliente**: Id, Nombre, Apellido, Teléfono (único), Dirección (opcional). Colección de órdenes.
- **OrdenLavado**: Id, ClienteId (FK), TipoServicio, Descripción, FechaRecepcion, FechaEntregaEstimada, Precio, Estado.
- **EstadoOrden**: Recibida, EnProceso, Lista, Entregada.

Relación: un Cliente puede tener varias Órdenes (1:N). Una Orden pertenece a un Cliente. Clave foránea con `DeleteBehavior.Restrict` para evitar eliminar clientes que tienen órdenes asociadas.

## Funcionalidades
### Gestión de clientes
- Registrar cliente (valida obligatoriedad y teléfono único).
- Listar todos los clientes.
- Buscar cliente por teléfono.
- Actualizar cliente.
- Eliminar cliente (no permite eliminar si tiene órdenes asociadas).

### Gestión de órdenes de lavado
- Registrar orden asociada a un cliente existente.
- Listar todas las órdenes.
- Listar órdenes de un cliente específico (historial).
- Listar órdenes por estado.
- Cambiar estado de una orden.
- Actualizar orden.
- Eliminar orden.

### Resumen de actividad
- Total de clientes, total de órdenes, órdenes pendientes, órdenes terminadas e ingresos totales (órdenes entregadas).

## Instalación y ejecución
Requisitos: .NET 10 SDK.

Desde la carpeta del proyecto:
```
dotnet build
dotnet run
```

Comando exacto para ejecutar:
```
dotnet run --project LavanderiaAppV2.csproj
```

## Base de datos
- Motor: SQLite.
- Archivo: `lavanderia_v2.db` (se crea en la carpeta donde se ejecuta la aplicación).
- La base de datos se inicializa automáticamente al iniciar la aplicación (`EnsureCreated`).
- Los datos persisten entre ejecuciones.

## Diferencias respecto a la primera versión
- Proyecto nuevo e independiente, desarrollado desde cero sin reutilizar código de la versión 1.
- Acceso a datos con Entity Framework Core (la referencia Bookcase usada ADO.NET puro).
- Inyección de dependencias centralizada con `Microsoft.Extensions.Hosting`.
- Interfaz con Spectre.Console (menús interactivos, tablas con colores).
- Entidades propias del negocio de lavandería (Cliente, OrdenLavado) y relación cliente→órdenes.

## Pruebas ejecutadas
Se verificó mediante un proyecto de prueba temporal:
- Creación automática de la base de datos.
- Registro, consulta, actualización y eliminación de clientes.
- Rechazo de teléfonos duplicados.
- Impedimento de eliminar clientes con órdenes asociadas.
- Registro, consulta, cambio de estado y eliminación de órdenes.
- Historial de órdenes por cliente y resumen de actividad.
Resultado: 19 pruebas OK, 0 fallos.
