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
        private readonly IRepositorioOrden _repositorioOrden;

        public RepositorioFacturaMySql(string connString, IRepositorioOrden repositorioOrden)
        {
            _connString = connString;
            _repositorioOrden = repositorioOrden;
            DatabaseHelper.EnsureDatabaseExists(_connString);
        }

        public void Guardar(Factura factura)
        {
            using var conn = new MySqlConnection(_connString);
            conn.Open();
            using var tran = conn.BeginTransaction();
            try
            {
                var cmd = conn.CreateCommand();
                cmd.Transaction = tran;
                cmd.CommandText = "INSERT INTO Factura (Id, FechaEmision, PacienteCedula, ValorTotal, ValorCopago, Descripcion) VALUES (@id, @fe, @pc, @vt, @vc, @desc)";
                cmd.Parameters.AddWithValue("@id", factura.Id.ToString());
                cmd.Parameters.AddWithValue("@fe", factura.FechaEmision);
                cmd.Parameters.AddWithValue("@pc", factura.Paciente?.Cedula);
                cmd.Parameters.AddWithValue("@vt", factura.ValorTotal);
                cmd.Parameters.AddWithValue("@vc", factura.ValorCopago);
                cmd.Parameters.AddWithValue("@desc", factura.Descripcion ?? string.Empty);
                cmd.ExecuteNonQuery();

                // insert FacturaOrden relations
                if (factura.Ordenes != null)
                {
                    foreach (var orden in factura.Ordenes)
                    {
                        var cmdRel = conn.CreateCommand();
                        cmdRel.Transaction = tran;
                        cmdRel.CommandText = "INSERT INTO FacturaOrden (Id, FacturaId, OrdenId) VALUES (@id, @fid, @oid)";
                        cmdRel.Parameters.AddWithValue("@id", Guid.NewGuid().ToString());
                        cmdRel.Parameters.AddWithValue("@fid", factura.Id.ToString());
                        cmdRel.Parameters.AddWithValue("@oid", orden.Id.ToString());
                        cmdRel.ExecuteNonQuery();
                    }
                }

                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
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

            // load associated orders for each factura
            foreach (var f in list)
            {
                var cmdRel = conn.CreateCommand();
                cmdRel.CommandText = "SELECT OrdenId FROM FacturaOrden WHERE FacturaId = @fid";
                cmdRel.Parameters.AddWithValue("@fid", f.Id.ToString());
                using var rdrRel = cmdRel.ExecuteReader();
                var ordenIds = new List<string>();
                while (rdrRel.Read())
                {
                    ordenIds.Add(rdrRel["OrdenId"] as string);
                }

                // fetch each order using repository
                var ordenes = new List<Orden>();
                foreach (var oid in ordenIds)
                {
                    if (Guid.TryParse(oid, out var guid))
                    {
                        var orden = _repositorioOrden.ObtenerTodas().FirstOrDefault(o => o.Id == guid);
                        if (orden != null) ordenes.Add(orden);
                    }
                }

                f.Ordenes = ordenes;
            }

            return list;
        }
    }
}
