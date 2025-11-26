using Clinica.Application.OutputPorts;
using Clinica.Models;
using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using Clinica.Infrastructure.Persistence;

namespace Clinica.Infrastructure.Adapters
{
    public class RepositorioRegistroMedicoMySql : IRepositorioRegistroMedico
    {
        private readonly string _connString;
        public RepositorioRegistroMedicoMySql(string connString)
        {
            _connString = connString;
            DatabaseHelper.EnsureDatabaseExists(_connString);
        }

        public void Guardar(RegistroMedico registro)
        {
            using var conn = new MySqlConnection(_connString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO RegistroMedico (Id, PacienteCedula, ProfesionalCedula, FechaRegistro, Diagnostico, Motivo, Tratamiento, Observaciones) VALUES (@id, @pced, @profced, @fr, @diag, @motivo, @trat, @obs)";
            cmd.Parameters.AddWithValue("@id", registro.Id.ToString());
            cmd.Parameters.AddWithValue("@pced", registro.Paciente?.Cedula);
            cmd.Parameters.AddWithValue("@profced", registro.Profesional?.Cedula);
            cmd.Parameters.AddWithValue("@fr", registro.FechaRegistro);
            cmd.Parameters.AddWithValue("@diag", registro.Diagnostico);
            cmd.Parameters.AddWithValue("@motivo", registro.Motivo);
            cmd.Parameters.AddWithValue("@trat", registro.Tratamiento);
            cmd.Parameters.AddWithValue("@obs", registro.Observaciones);
            cmd.ExecuteNonQuery();
        }

        public List<RegistroMedico> ObtenerTodos()
        {
            var list = new List<RegistroMedico>();
            using var conn = new MySqlConnection(_connString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT r.*, p.NombreCompleto as PacienteNombre, u.NombreCompleto as ProfesionalNombre FROM RegistroMedico r LEFT JOIN Paciente p ON r.PacienteCedula = p.Cedula LEFT JOIN Usuario u ON r.ProfesionalCedula = u.Cedula";
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                var r = new RegistroMedico
                {
                    Id = Guid.Parse(rdr.GetString("Id")),
                    FechaRegistro = rdr.IsDBNull(rdr.GetOrdinal("FechaRegistro")) ? DateTime.MinValue : rdr.GetDateTime("FechaRegistro"),
                    Diagnostico = rdr["Diagnostico"] as string,
                    Motivo = rdr["Motivo"] as string,
                    Tratamiento = rdr["Tratamiento"] as string,
                    Observaciones = rdr["Observaciones"] as string
                };

                if (!rdr.IsDBNull(rdr.GetOrdinal("PacienteCedula")))
                {
                    r.Paciente = new Paciente { Cedula = rdr["PacienteCedula"] as string, NombreCompleto = rdr["PacienteNombre"] as string };
                }

                if (!rdr.IsDBNull(rdr.GetOrdinal("ProfesionalCedula")))
                {
                    r.Profesional = new Usuario { Cedula = rdr["ProfesionalCedula"] as string, NombreCompleto = rdr["ProfesionalNombre"] as string };
                }

                list.Add(r);
            }

            return list;
        }

        public List<RegistroMedico> ObtenerPorPaciente(string cedulaPaciente)
        {
            var list = new List<RegistroMedico>();
            using var conn = new MySqlConnection(_connString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT r.*, p.NombreCompleto as PacienteNombre, u.NombreCompleto as ProfesionalNombre FROM RegistroMedico r LEFT JOIN Paciente p ON r.PacienteCedula = p.Cedula LEFT JOIN Usuario u ON r.ProfesionalCedula = u.Cedula WHERE r.PacienteCedula = @ced";
            cmd.Parameters.AddWithValue("@ced", cedulaPaciente);
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                var r = new RegistroMedico
                {
                    Id = Guid.Parse(rdr.GetString("Id")),
                    FechaRegistro = rdr.IsDBNull(rdr.GetOrdinal("FechaRegistro")) ? DateTime.MinValue : rdr.GetDateTime("FechaRegistro"),
                    Diagnostico = rdr["Diagnostico"] as string,
                    Motivo = rdr["Motivo"] as string,
                    Tratamiento = rdr["Tratamiento"] as string,
                    Observaciones = rdr["Observaciones"] as string
                };

                if (!rdr.IsDBNull(rdr.GetOrdinal("PacienteCedula")))
                {
                    r.Paciente = new Paciente { Cedula = rdr["PacienteCedula"] as string, NombreCompleto = rdr["PacienteNombre"] as string };
                }

                if (!rdr.IsDBNull(rdr.GetOrdinal("ProfesionalCedula")))
                {
                    r.Profesional = new Usuario { Cedula = rdr["ProfesionalCedula"] as string, NombreCompleto = rdr["ProfesionalNombre"] as string };
                }

                list.Add(r);
            }

            return list;
        }
    }
}
