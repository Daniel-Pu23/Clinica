using Clinica.Application.OutputPorts;
using Clinica.Models;
using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using Clinica.Infrastructure.Persistence;

namespace Clinica.Infrastructure.Adapters
{
    public class RepositorioVisitaMySql : IRepositorioVisita
    {
        private readonly string _connString;
        public RepositorioVisitaMySql(string connString)
        {
            _connString = connString;
            DatabaseHelper.EnsureDatabaseExists(_connString);
        }

        public void Guardar(Visita visita)
        {
            using var conn = new MySqlConnection(_connString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Visita (Id, PacienteCedula, ProfesionalCedula, FechaHora, MotivoConsulta, Observaciones) VALUES (@id, @pced, @profCed, @fh, @mot, @obs)";
            cmd.Parameters.AddWithValue("@id", visita.Id.ToString());
            cmd.Parameters.AddWithValue("@pced", (object)visita.Paciente?.Cedula ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@profCed", (object)visita.Profesional?.Cedula ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@fh", visita.FechaHora);
            cmd.Parameters.AddWithValue("@mot", visita.MotivoConsulta);
            cmd.Parameters.AddWithValue("@obs", visita.Observaciones);
            cmd.ExecuteNonQuery();
        }

        public List<Visita> ObtenerTodas()
        {
            var list = new List<Visita>();
            using var conn = new MySqlConnection(_connString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT v.*, p.NombreCompleto as PacienteNombre, u.NombreCompleto as ProfesionalNombre FROM Visita v LEFT JOIN Paciente p ON v.PacienteCedula = p.Cedula LEFT JOIN Usuario u ON v.ProfesionalCedula = u.Cedula";
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                var v = new Visita
                {
                    Id = Guid.Parse(rdr.GetString("Id")),
                    FechaHora = rdr.IsDBNull(rdr.GetOrdinal("FechaHora")) ? DateTime.MinValue : rdr.GetDateTime("FechaHora"),
                    MotivoConsulta = rdr.IsDBNull(rdr.GetOrdinal("MotivoConsulta")) ? null : rdr.GetString("MotivoConsulta"),
                    Observaciones = rdr.IsDBNull(rdr.GetOrdinal("Observaciones")) ? null : rdr.GetString("Observaciones")
                };

                if (!rdr.IsDBNull(rdr.GetOrdinal("PacienteCedula")))
                {
                    var ced = rdr.IsDBNull(rdr.GetOrdinal("PacienteCedula")) ? null : rdr.GetString("PacienteCedula");
                    v.Paciente = new Paciente { Cedula = ced, NombreCompleto = rdr.IsDBNull(rdr.GetOrdinal("PacienteNombre")) ? null : rdr.GetString("PacienteNombre") };
                }

                if (!rdr.IsDBNull(rdr.GetOrdinal("ProfesionalCedula")))
                {
                    var cedProf = rdr.IsDBNull(rdr.GetOrdinal("ProfesionalCedula")) ? null : rdr.GetString("ProfesionalCedula");
                    v.Profesional = new Usuario { Cedula = cedProf, NombreCompleto = rdr.IsDBNull(rdr.GetOrdinal("ProfesionalNombre")) ? null : rdr.GetString("ProfesionalNombre") };
                }

                list.Add(v);
            }

            return list;
        }

        public bool Actualizar(Visita visita)
        {
            if (visita == null) return false;
            using var conn = new MySqlConnection(_connString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Visita SET PacienteCedula = @pced, ProfesionalCedula = @profCed, FechaHora = @fh, MotivoConsulta = @mot, Observaciones = @obs WHERE Id = @id";
            cmd.Parameters.AddWithValue("@id", visita.Id.ToString());
            cmd.Parameters.AddWithValue("@pced", (object)visita.Paciente?.Cedula ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@profCed", (object)visita.Profesional?.Cedula ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@fh", visita.FechaHora);
            cmd.Parameters.AddWithValue("@mot", visita.MotivoConsulta ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@obs", visita.Observaciones ?? (object)DBNull.Value);

            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
