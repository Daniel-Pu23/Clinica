using MySql.Data.MySqlClient;
using System;
using System.Data;

namespace Clinica.Infrastructure.Persistence
{
    internal static class DatabaseHelper
    {
        // The provided connection string should point to the server (e.g., server=localhost;user id=root;password=...)
        // This helper will create the database and the necessary tables if they don't exist.
        public static void EnsureDatabaseExists(string fullConnectionString)
        {
            // Expect fullConnectionString contains Database=Name; if not, we will attempt to create DB named `clinica`.
            var builder = new MySqlConnectionStringBuilder(fullConnectionString);
            string database = builder.Database;
            if (string.IsNullOrWhiteSpace(database)) database = "clinica";

            // connect without database to create it if necessary
            var masterBuilder = new MySqlConnectionStringBuilder(fullConnectionString) { Database = "" };
            using var conn = new MySqlConnection(masterBuilder.ConnectionString);
            conn.Open();

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = $"CREATE DATABASE IF NOT EXISTS `{database}` CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;";
                cmd.ExecuteNonQuery();
            }

            // create tables
            var dbBuilder = new MySqlConnectionStringBuilder(fullConnectionString) { Database = database };
            using var dbConn = new MySqlConnection(dbBuilder.ConnectionString);
            dbConn.Open();

            using (var cmd = dbConn.CreateCommand())
            {
                cmd.CommandText = @"CREATE TABLE IF NOT EXISTS Paciente (
                    Cedula VARCHAR(50) PRIMARY KEY,
                    NombreCompleto VARCHAR(200),
                    Telefono VARCHAR(50),
                    Direccion VARCHAR(250),
                    CorreoElectronico VARCHAR(200),
                    FechaNacimiento DATETIME,
                    Genero INT,
                    ContactoNombre VARCHAR(200),
                    ContactoTelefono VARCHAR(50),
                    ContactoParentesco VARCHAR(100),
                    SeguroAseguradora VARCHAR(200),
                    SeguroPoliza VARCHAR(100),
                    SeguroVigencia DATETIME,
                    SeguroActivo TINYINT(1)
                );";
                cmd.ExecuteNonQuery();
            }

            // other tables minimal implementations
            using (var cmd = dbConn.CreateCommand())
            {
                cmd.CommandText = @"CREATE TABLE IF NOT EXISTS Usuario (
                    Cedula VARCHAR(50) PRIMARY KEY,
                    NombreCompleto VARCHAR(200),
                    Telefono VARCHAR(50),
                    Direccion VARCHAR(250),
                    CorreoElectronico VARCHAR(200),
                    FechaNacimiento DATETIME,
                    NombreUsuario VARCHAR(100),
                    Contrasena VARCHAR(200),
                    Rol INT
                );";
                cmd.ExecuteNonQuery();
            }

            using (var cmd = dbConn.CreateCommand())
            {
                cmd.CommandText = @"CREATE TABLE IF NOT EXISTS Visita (
                    Id CHAR(36) PRIMARY KEY,
                    PacienteCedula VARCHAR(50),
                    ProfesionalCedula VARCHAR(50),
                    FechaHora DATETIME,
                    MotivoConsulta TEXT,
                    Observaciones TEXT,
                    FOREIGN KEY (PacienteCedula) REFERENCES Paciente(Cedula),
                    FOREIGN KEY (ProfesionalCedula) REFERENCES Usuario(Cedula)
                );";
                cmd.ExecuteNonQuery();
            }

            using (var cmd = dbConn.CreateCommand())
            {
                cmd.CommandText = @"CREATE TABLE IF NOT EXISTS Factura (
                    Id CHAR(36) PRIMARY KEY,
                    FechaEmision DATETIME,
                    PacienteCedula VARCHAR(50),
                    ValorTotal DECIMAL(18,2),
                    ValorCopago DECIMAL(18,2),
                    Descripcion TEXT,
                    FOREIGN KEY (PacienteCedula) REFERENCES Paciente(Cedula)
                );";
                cmd.ExecuteNonQuery();
            }

            // RegistroMedico
            using (var cmd = dbConn.CreateCommand())
            {
                cmd.CommandText = @"CREATE TABLE IF NOT EXISTS RegistroMedico (
                    Id CHAR(36) PRIMARY KEY,
                    HistoriaId CHAR(36),
                    PacienteCedula VARCHAR(50),
                    ProfesionalCedula VARCHAR(50),
                    FechaRegistro DATETIME,
                    Diagnostico TEXT,
                    Motivo TEXT,
                    Tratamiento TEXT,
                    Observaciones TEXT,
                    FOREIGN KEY (PacienteCedula) REFERENCES Paciente(Cedula),
                    FOREIGN KEY (ProfesionalCedula) REFERENCES Usuario(Cedula),
                    FOREIGN KEY (HistoriaId) REFERENCES HistoriaClinica(Id)
                );";
                cmd.ExecuteNonQuery();
            }

            using (var cmd = dbConn.CreateCommand())
            {
                cmd.CommandText = @"CREATE TABLE IF NOT EXISTS Orden (
                    Id CHAR(36) PRIMARY KEY,
                    PacienteCedula VARCHAR(50),
                    ProfesionalCedula VARCHAR(50),
                    FechaCreacion DATETIME,
                    Tipo VARCHAR(100),
                    Detalle TEXT,
                    FOREIGN KEY (PacienteCedula) REFERENCES Paciente(Cedula),
                    FOREIGN KEY (ProfesionalCedula) REFERENCES Usuario(Cedula)
                );";
                cmd.ExecuteNonQuery();
            }

            using (var cmd = dbConn.CreateCommand())
            {
                cmd.CommandText = @"CREATE TABLE IF NOT EXISTS OrdenItem (
                    Id CHAR(36) PRIMARY KEY,
                    OrdenId CHAR(36),
                    NumeroItem INT,
                    TipoItem VARCHAR(100),
                    Detalle TEXT,
                    Costo DECIMAL(18,2),
                    FOREIGN KEY (OrdenId) REFERENCES Orden(Id)
                );";
                cmd.ExecuteNonQuery();
            }

            // relation table between Factura and Orden
            using (var cmd = dbConn.CreateCommand())
            {
                cmd.CommandText = @"CREATE TABLE IF NOT EXISTS FacturaOrden (
                    Id CHAR(36) PRIMARY KEY,
                    FacturaId CHAR(36),
                    OrdenId CHAR(36),
                    FOREIGN KEY (FacturaId) REFERENCES Factura(Id),
                    FOREIGN KEY (OrdenId) REFERENCES Orden(Id)
                );";
                cmd.ExecuteNonQuery();
            }

            using (var cmd = dbConn.CreateCommand())
            {
                cmd.CommandText = @"CREATE TABLE IF NOT EXISTS HistoriaClinica (
                    Id CHAR(36) PRIMARY KEY,
                    PacienteCedula VARCHAR(50),
                    Descripcion TEXT,
                    FechaCreacion DATETIME,
                    FechaCierre DATETIME,
                    FOREIGN KEY (PacienteCedula) REFERENCES Paciente(Cedula)
                );";
                cmd.ExecuteNonQuery();
            }

            // Ensure columns that may be missing in older DB schemas are added
            EnsureColumnExists(dbConn, database, "Orden", "ProfesionalCedula", "VARCHAR(50)");
            EnsureColumnExists(dbConn, database, "OrdenItem", "Costo", "DECIMAL(18,2)");
        }

        private static void EnsureColumnExists(MySqlConnection dbConn, string database, string tableName, string columnName, string columnDefinition)
        {
            using var cmd = dbConn.CreateCommand();
            cmd.CommandText = @"SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS
                                WHERE TABLE_SCHEMA = @db AND TABLE_NAME = @table AND COLUMN_NAME = @column";
            cmd.Parameters.AddWithValue("@db", database);
            cmd.Parameters.AddWithValue("@table", tableName);
            cmd.Parameters.AddWithValue("@column", columnName);
            var exists = Convert.ToInt32(cmd.ExecuteScalar());
            if (exists == 0)
            {
                using var alter = dbConn.CreateCommand();
                alter.CommandText = $"ALTER TABLE `{tableName}` ADD COLUMN `{columnName}` {columnDefinition};";
                alter.ExecuteNonQuery();
            }
        }
    }
}
