using Clinica.Application.OutputPorts;
using Clinica.Models;
using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using Clinica.Infrastructure.Persistence;

namespace Clinica.Infrastructure.Adapters
{
    public class RepositorioFacturaMySql : IRepositorioFactura
    {
        private readonly string _connString;
        public RepositorioFacturaMySql(string connString)
        {
            _connString = connString;
            DatabaseHelper.EnsureDatabaseExists(_connString);
        }

        public void Guardar(Factura factura)
        {
            using var conn = new MySqlConnection(_connString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Factura (Id, FechaEmision, PacienteCedula, ValorTotal, ValorCopago, Descripcion) VALUES (@id, @fe, @pc, @vt, @vc, @desc)";
            cmd.Parameters.AddWithValue("@id", factura.Id.ToString());
            cmd.Parameters.AddWithValue("@fe", factura.FechaEmision);
            cmd.Parameters.AddWithValue("@pc", factura.Paciente?.Cedula);
            cmd.Parameters.AddWithValue("@vt", factura.ValorTotal);
            cmd.Parameters.AddWithValue("@vc", factura.ValorCopago);
            cmd.Parameters.AddWithValue("@desc", factura.Descripcion);
            cmd.ExecuteNonQuery();
        }

        public List<Factura> ObtenerTodas()
        {
            var list = new List<Factura>();
            using var conn = new MySqlConnection(_connString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT f.*, p.NombreCompleto as PacienteNombre FROM Factura f LEFT JOIN Paciente p ON f.PacienteCedula = p.Cedula";
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                var f = new Factura
                {
                    Id = Guid.Parse(rdr.GetString("Id")),
                    FechaEmision = rdr.IsDBNull(rdr.GetOrdinal("FechaEmision")) ? DateTime.MinValue : rdr.GetDateTime("FechaEmision"),
                    ValorTotal = rdr.IsDBNull(rdr.GetOrdinal("ValorTotal")) ? 0 : rdr.GetDecimal("ValorTotal"),
                    ValorCopago = rdr.IsDBNull(rdr.GetOrdinal("ValorCopago")) ? 0 : rdr.GetDecimal("ValorCopago"),
                    Descripcion = rdr["Descripcion"] as string
                };

                if (!rdr.IsDBNull(rdr.GetOrdinal("PacienteCedula")))
                {
                    f.Paciente = new Paciente { Cedula = rdr["PacienteCedula"] as string, NombreCompleto = rdr["PacienteNombre"] as string };
                }

                list.Add(f);
            }

            return list;
        }
    }
}
