# C4 - Nivel 2: Contenedores

Este nivel describe los contenedores (aplicaciones/procesos) que componen el sistema.

## Contenedores principales

1. Aplicación de Escritorio - `clinicaForm` (Windows Forms)
   - Tecnología: .NET 8, WinForms
   - Descripción: Interfaz gráfica para que el personal de la clínica gestione pacientes, usuarios, visitas, órdenes, facturas y registros médicos.
   - Componentes alojados: formularios (`FormMain`, `UsuarioForm`, `PacienteForm`, `VisitaForm`, `OrdenForm`, `FacturaForm`, `RegistroMedicoForm`, etc.).

2. Base de Datos - MySQL
   - Tecnología: MySQL
   - Descripción: Almacena las tablas principales (`Paciente`, `Usuario`, `Visita`, `Factura`, `RegistroMedico`, `Orden`, `HistoriaClinica`).
   - Inicialización: `Infrastructure/Persistence/DatabaseHelper` crea la base de datos y tablas si no existen.

## Comunicación entre contenedores
- La aplicación de escritorio se comunica directamente con MySQL usando el conector `MySql.Data`.
- No hay API HTTP ni servicios intermedios en la arquitectura actual.

## Diagrama (texto)
[WinForms App (clinicaForm)] -- (MySql.Data) --> [MySQL Database]

## Responsabilidades y límites
- La aplicación de escritorio contiene la UI, la lógica de dominio y los adaptadores de persistencia (repositorios MySQL). Esto simplifica el despliegue (solo cliente) pero acopla la lógica de negocio y la persistencia al cliente.

## Recomendaciones
- Para escalar o permitir múltiples clientes, extraer una API (por ejemplo, ASP.NET Core) que exponga los casos de uso y centralice el acceso a la base de datos.
- Reinforce DI usando `IServiceCollection` para facilitar testeo y sustitución de adaptadores.
