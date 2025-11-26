# C4 - Nivel 3: Componentes

Este documento describe los componentes internos del contenedor principal (`clinicaForm`) y sus responsabilidades.

## Estructura de carpetas relevante
- `Application` - Casos de uso y puertos de entrada.
- `Domain` - Servicios del dominio y validadores.
- `Infrastructure/Adapters` - Implementaciones de repositorios (MySQL y simuladores en consola).
- `Infrastructure/GUI` - Formularios WinForms.
- `Infrastructure/Persistence` - Helper para inicializar la base de datos.
- `Infrastructure/Config` - `ServiceFactory` y configuración.

## Componentes clave

### 1. Formularios (UI)
- `FormMain` - Panel principal con acceso a las diferentes funciones.
- `UsuarioForm`, `PacienteForm`, `VisitaForm`, `OrdenForm`, `FacturaForm`, `RegistroMedicoForm`, `DatosVitalesForm` - Formularios para gestión de entidades.
- Responsabilidad: recolectar input del usuario, crear modelos y llamar a los casos de uso/servicios para persistencia.

### 2. Casos de Uso (Application -> UseCases)
- `RegistrarPacienteUseCase`, `RegistrarVisitaUseCase`, etc.
- Responsabilidad: orquestar operaciones, construir modelos y delegar a los servicios de dominio.

### 3. Servicios del Dominio (Domain/Services)
- `ServicioPaciente`, `ServicioUsuario`, `ServicioVisita`, `ServicioRegistroMedico`, `ServicioOrden`, `ServicioFactura`, `ServicioHistoriaClinica`.
- Responsabilidad: aplicar reglas de negocio, validación a través de validadores y delegar persistencia a repositorios.

### 4. Repositorios (Application/OutputPorts + Infrastructure/Adapters)
- Interfaces: `IRepositorioPaciente`, `IRepositorioUsuario`, `IRepositorioVisita`, `IRepositorioFactura`, `IRepositorioRegistroMedico`, `IRepositorioOrden`, `IRepositorioHistoriaClinica`.
- Implementaciones MySQL: `RepositorioPacienteMySql`, `RepositorioUsuarioMySql`, `RepositorioVisitaMySql`, `RepositorioFacturaMySql`, `RepositorioRegistroMedicoMySql`, `RepositorioOrdenMySql`, `RepositorioHistoriaClinicaMySql`.
- Responsabilidad: abstracción de persistencia; ejecutar queries SQL y mapear resultados a entidades.

### 5. Persistencia / Helper
- `DatabaseHelper.EnsureDatabaseExists` — crea la base de datos y tablas necesarias al iniciar.

### 6. Configuración / Fábrica de Servicios
- `ServiceFactory` — resuelve instancias concretas de repositorios y servicios. Actualmente es una fábrica manual que lee `appsettings.json`.

## Diagrama (texto)
[Form UI] -> [UseCase] -> [Servicio Dominio] -> [Repositorio (MySQL)] -> [Base de Datos]

## Notas de integración
- Los Form reciben servicios por inyección manual desde `FormMain` usando `ServiceFactory`.
- Validadores (`ValidadorPaciente`, `ValidadorUsuario`, `ValidadorOrden`) son inyectados en los servicios al crearse.

