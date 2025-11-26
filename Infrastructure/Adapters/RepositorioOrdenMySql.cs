using Clinica.Application.OutputPorts;
using Clinica.Models;
using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using Clinica.Infrastructure.Persistence;

namespace Clinica.Infrastructure.Adapters
{
    public class RepositorioOrdenMySql : IRepositorioOrden
    {
        private readonly string _connString;
        public RepositorioOrdenMySql(string connString)
        {
            _connString = connString;
            DatabaseHelper.EnsureDatabaseExists(_connString);
        }

        public void Guardar(Orden orden)
        {
            using var conn = new MySqlConnection(_connString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Orden (Id, PacienteCedula, FechaCreacion, Tipo, Detalle) VALUES (@id, @pced, @fecha, @tipo, @detalle)";
            cmd.Parameters.AddWithValue("@id", orden.Id.ToString());
            cmd.Parameters.AddWithValue("@pced", orden.Paciente?.Cedula);
            cmd.Parameters.AddWithValue("@fecha", orden.FechaCreacion);
            cmd.Parameters.AddWithValue("@tipo", orden.GetType().Name);
            cmd.Parameters.AddWithValue("@detalle", "");
            cmd.ExecuteNonQuery();
        }

        public List<Orden> ObtenerTodas()
        {
            var list = new List<Orden>();
            using var conn = new MySqlConnection(_connString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Orden";
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                var o = new Orden
                {
                    Id = Guid.Parse(rdr.GetString("Id")),
                    FechaCreacion = rdr.IsDBNull(rdr.GetOrdinal("FechaCreacion")) ? DateTime.MinValue : rdr.GetDateTime("FechaCreacion")
                };

                if (!rdr.IsDBNull(rdr.GetOrdinal("PacienteCedula")))
                {
                    o.Paciente = new Paciente { Cedula = rdr["PacienteCedula"] as string };
                }

                list.Add(o);
            }

            return list;
        }
    }
}
