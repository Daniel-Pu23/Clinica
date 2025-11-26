# C4 - Nivel 4: Código (Detalle de implementación)

Este documento describe clases y patrones de diseño dentro del código fuente.

## Clases y responsabilidades principales

### Entidades (Domain/Entities)
- `Paciente` - Modelo de paciente con datos personales, contacto y seguro.
- `Usuario` - Modelo de usuario/profesional con credenciales y rol.
- `Visita` - Representa una visita médica.
- `Orden`, `OrdenMedicamento`, `OrdenProcedimiento`, `OrdenAyudaDiagnostica` - Modelan órdenes médicas y sus items.
- `RegistroMedico`, `Factura`, `HistoriaClinica`, `DatosVitales`.

### Repositorios (Adapters)
- Cada repositorio MySQL implementa su interfaz correspondiente en `Application/OutputPorts`.
- Ejemplo: `RepositorioPacienteMySql` implementa `IRepositorioPaciente` y provee `Agregar`, `BuscarPorCedula` y `Actualizar` usando `MySqlConnection` y sentencias SQL.

### Servicios de Dominio
- Cada servicio encapsula lógica de negocio y utiliza validadores.
- `ServicioPaciente` valida usando `ValidadorPaciente` y persiste con `IRepositorioPaciente`.

### Fábrica de servicios (`ServiceFactory`)
- Lee `Infrastructure/Config/appsettings.json` para obtener cadena de conexión.
- Crea repositorios MySQL y servicios con validadores.
- Es un enfoque simple para inyección manual; recomendable migrar a `IServiceCollection`.

## Ejemplo de flujo (crear paciente desde UI)
1. El usuario completa el formulario `PacienteForm`.
2. `PacienteForm` crea una instancia de `Paciente` y llama a `_servicioPaciente.RegistrarPaciente(paciente)`.
3. `ServicioPaciente` aplica `ValidadorPaciente.EsValido(paciente)`.
4. Si es válido, `ServicioPaciente` llama a `IRepositorioPaciente.Agregar(paciente)` (ej. `RepositorioPacienteMySql.Agregar`).
5. El repositorio ejecuta la sentencia `INSERT` en MySQL.

## Buenas prácticas y recomendaciones de código
- Validaciones: mantenerlo en validadores del dominio que implementen `IValidador*`.
- Separación de responsabilidades: UI -> Casos de uso -> Servicio de dominio -> Repositorio.
- Manejo de excepciones: envolver accesos a BD con try/catch y retornar errores manejables.
- Reutilizar `DatabaseHelper` y migrar a migraciones gestionadas (por ejemplo, Flyway o Entity Framework Migrations) si se requiere control de versiones de esquema.

## Cómo extender
- Añadir un nuevo repositorio: crear interfaz en `Application/OutputPorts` y su implementación en `Infrastructure/Adapters`.
- Añadir un nuevo servicio: crear clase en `Domain/Services` que reciba la interfaz del repositorio y validadores.
- Registrar en `ServiceFactory` o en el contenedor DI si se migra a `IServiceCollection`.

