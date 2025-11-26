# C4 - Nivel 1: Contexto del Sistema

## Nombre del sistema
Clínica (cliente de escritorio) - `clinicaForm`

## Propósito
Aplicación de escritorio para gestionar pacientes, usuarios (profesionales), visitas médicas, órdenes, facturas y registros médicos. Provee interfaz GUI para crear/consultar y persistir datos en MySQL.

## Usuarios principales
- Administrador: gestiona usuarios, pacientes y datos maestros.
- Recepcionista: registra pacientes, visitas y genera facturas.
- Profesional Médico: registra visitas, ordenes y registros médicos.

## Sistemas externos
- Servidor MySQL: almacena la información de la clínica.

## Límites del sistema
La aplicación es un cliente de escritorio (Windows Forms) que corre en .NET 8. No es una aplicación web ni un servicio distribuido; accede directamente a la base de datos MySQL.

## Resumen de responsabilidades
- UI (Windows Forms) para operación por parte del personal de la clínica.
- Lógica de dominio (servicios) que valida y orquesta operaciones.
- Repositorios que implementan persistencia (adaptadores MySQL o repositorios en memoria).
- Helpers/Configuración para inicializar BD y resolver dependencias básicas.

## Diagrama (texto)
[Usuario] -> [Aplicación Clínica (Windows Forms)] -> [MySQL]

- El usuario interactúa con la UI.
- La UI invoca casos de uso/servicios del dominio.
- Los servicios usan repositorios para persistencia en MySQL.

