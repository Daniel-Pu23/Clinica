using Clinica.Application.OutputPorts;
using Clinica.Domain.Entities;
using Clinica.Models;
using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using Clinica.Infrastructure.Persistence;

namespace Clinica.Infrastructure.Adapters
{
    public class RepositorioHistoriaClinicaMySql : IRepositorioHistoriaClinica
    {
        private readonly string _connString;
        public RepositorioHistoriaClinicaMySql(string connString)
        {
            _connString = connString;
            DatabaseHelper.EnsureDatabaseExists(_connString);
        }

        public void Guardar(HistoriaClinica historia)
        {
            using var conn = new MySqlConnection(_connString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO HistoriaClinica (Id, PacienteCedula, Descripcion, FechaCreacion) VALUES (@id, @pced, @desc, @fc)";
            cmd.Parameters.AddWithValue("@id", historia.Id.ToString());
            cmd.Parameters.AddWithValue("@pced", historia.Paciente?.Cedula);
            cmd.Parameters.AddWithValue("@desc", string.Join("\n", historia.RegistrosMedicos?.ConvertAll(r => r.Diagnostico ?? string.Empty)));
            cmd.Parameters.AddWithValue("@fc", historia.FechaCreacion);
            cmd.ExecuteNonQuery();
        }

        public List<HistoriaClinica> ObtenerTodas()
        {
            var list = new List<HistoriaClinica>();
            using var conn = new MySqlConnection(_connString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM HistoriaClinica";
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                var h = new HistoriaClinica
                {
                    Id = Guid.Parse(rdr.GetString("Id")),
                    FechaCreacion = rdr.IsDBNull(rdr.GetOrdinal("FechaCreacion")) ? DateTime.MinValue : rdr.GetDateTime("FechaCreacion")
                };

                if (!rdr.IsDBNull(rdr.GetOrdinal("PacienteCedula")))
                {
                    h.Paciente = new Paciente { Cedula = rdr["PacienteCedula"] as string };
                }

                list.Add(h);
            }

            return list;
        }
    }
}
