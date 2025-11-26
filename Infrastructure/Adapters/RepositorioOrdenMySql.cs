using Clinica.Application.OutputPorts;
using Clinica.Models;
using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using Clinica.Infrastructure.Persistence;
using Clinica.Infrastructure.Config;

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
            if (orden == null) throw new ArgumentNullException(nameof(orden));
            if (orden.Items == null || orden.Items.Count == 0) throw new ArgumentException("La orden debe tener al menos un ítem.");

            // ensure Id and FechaCreacion
            if (orden.Id == Guid.Empty) orden.Id = Guid.NewGuid();
            if (orden.FechaCreacion == default) orden.FechaCreacion = DateTime.Now;

            // basic item checks
            foreach (var item in orden.Items)
            {
                if (item == null) throw new ArgumentException("Ítem de orden nulo no permitido.");
                if (item.Costo <= 0) throw new ArgumentException("Cada ítem debe tener costo mayor que 0.");
            }

            try
            {
                using var conn = new MySqlConnection(_connString);
                conn.Open();
                using var tran = conn.BeginTransaction();

                var cmd = conn.CreateCommand();
                cmd.Transaction = tran;
                cmd.CommandText = "INSERT INTO Orden (Id, PacienteCedula, ProfesionalCedula, FechaCreacion, Tipo, Detalle) VALUES (@id, @pced, @prof, @fecha, @tipo, @detalle)";
                cmd.Parameters.AddWithValue("@id", orden.Id.ToString());
                cmd.Parameters.AddWithValue("@pced", orden.Paciente?.Cedula ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@prof", orden.Profesional?.Cedula ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@fecha", orden.FechaCreacion);
                cmd.Parameters.AddWithValue("@tipo", orden.GetType().Name);
                cmd.Parameters.AddWithValue("@detalle", "");
                cmd.ExecuteNonQuery();

                // Insert items
                foreach (var item in orden.Items)
                {
                    var cmdI = conn.CreateCommand();
                    cmdI.Transaction = tran;
                    cmdI.CommandText = "INSERT INTO OrdenItem (Id, OrdenId, NumeroItem, TipoItem, Detalle, Costo) VALUES (@id, @oid, @num, @tipo, @det, @costo)";
                    cmdI.Parameters.AddWithValue("@id", Guid.NewGuid().ToString());
                    cmdI.Parameters.AddWithValue("@oid", orden.Id.ToString());
                    cmdI.Parameters.AddWithValue("@num", item.NumeroItem);
                    cmdI.Parameters.AddWithValue("@tipo", item.GetType().Name);
                    cmdI.Parameters.AddWithValue("@det", item.Describir() ?? string.Empty);
                    cmdI.Parameters.AddWithValue("@costo", item.Costo);
                    cmdI.ExecuteNonQuery();
                }

                tran.Commit();
            }
            catch (Exception ex)
            {
                Logger.Log($"RepositorioOrdenMySql.Guardar error: {ex}");
                throw;
            }
        }

        public List<Orden> ObtenerTodas()
        {
            try
            {
                var list = new List<Orden>();
                using var conn = new MySqlConnection(_connString);
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT * FROM Orden";

                using (var rdr = cmd.ExecuteReader())
                {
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

                        if (!rdr.IsDBNull(rdr.GetOrdinal("ProfesionalCedula")))
                        {
                            o.Profesional = new Usuario { Cedula = rdr["ProfesionalCedula"] as string };
                        }

                        list.Add(o);
                    }
                }

                // load items per order
                foreach (var o in list)
                {
                    var cmdIt = conn.CreateCommand();
                    cmdIt.CommandText = "SELECT * FROM OrdenItem WHERE OrdenId = @oid ORDER BY NumeroItem";
                    cmdIt.Parameters.AddWithValue("@oid", o.Id.ToString());
                    using (var rdrIt = cmdIt.ExecuteReader())
                    {
                        var items = new List<ItemOrden>();
                        while (rdrIt.Read())
                        {
                            var tipo = rdrIt["TipoItem"] as string;
                            ItemOrden item = null;
                            switch (tipo)
                            {
                                case nameof(OrdenMedicamento):
                                    item = new OrdenMedicamento { NombreMedicamento = rdrIt["Detalle"] as string };
                                    break;
                                case nameof(OrdenProcedimiento):
                                    item = new OrdenProcedimiento { NombreProcedimiento = rdrIt["Detalle"] as string };
                                    break;
                                case nameof(OrdenAyudaDiagnostica):
                                    item = new OrdenAyudaDiagnostica { TipoEstudio = rdrIt["Detalle"] as string };
                                    break;
                            }

                            if (item != null)
                            {
                                item.NumeroItem = rdrIt.IsDBNull(rdrIt.GetOrdinal("NumeroItem")) ? 0 : rdrIt.GetInt32("NumeroItem");
                                item.Costo = rdrIt.IsDBNull(rdrIt.GetOrdinal("Costo")) ? 0 : rdrIt.GetDecimal("Costo");
                                items.Add(item);
                            }
                        }

                        o.Items = items;
                    }
                }

                return list;
            }
            catch (Exception ex)
            {
                Logger.Log($"RepositorioOrdenMySql.ObtenerTodas error: {ex}");
                // rethrow so caller can display full message or choose fallback
                throw;
            }
        }

        public Orden BuscarPorId(Guid id)
        {
            try
            {
                using var conn = new MySqlConnection(_connString);
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT * FROM Orden WHERE Id = @id LIMIT 1";
                cmd.Parameters.AddWithValue("@id", id.ToString());

                Orden o = null;
                using (var rdr = cmd.ExecuteReader())
                {
                    if (!rdr.Read()) return null;

                    o = new Orden
                    {
                        Id = Guid.Parse(rdr.GetString("Id")),
                        FechaCreacion = rdr.IsDBNull(rdr.GetOrdinal("FechaCreacion")) ? DateTime.MinValue : rdr.GetDateTime("FechaCreacion")
                    };

                    if (!rdr.IsDBNull(rdr.GetOrdinal("PacienteCedula")))
                    {
                        o.Paciente = new Paciente { Cedula = rdr["PacienteCedula"] as string };
                    }

                    if (!rdr.IsDBNull(rdr.GetOrdinal("ProfesionalCedula")))
                    {
                        o.Profesional = new Usuario { Cedula = rdr["ProfesionalCedula"] as string };
                    }
                }

                // load items
                var cmdIt = conn.CreateCommand();
                cmdIt.CommandText = "SELECT * FROM OrdenItem WHERE OrdenId = @oid ORDER BY NumeroItem";
                cmdIt.Parameters.AddWithValue("@oid", o.Id.ToString());
                using (var rdrIt = cmdIt.ExecuteReader())
                {
                    var items = new List<ItemOrden>();
                    while (rdrIt.Read())
                    {
                        var tipo = rdrIt["TipoItem"] as string;
                        ItemOrden item = null;
                        switch (tipo)
                        {
                            case nameof(OrdenMedicamento):
                                item = new OrdenMedicamento { NombreMedicamento = rdrIt["Detalle"] as string };
                                break;
                            case nameof(OrdenProcedimiento):
                                item = new OrdenProcedimiento { NombreProcedimiento = rdrIt["Detalle"] as string };
                                break;
                            case nameof(OrdenAyudaDiagnostica):
                                item = new OrdenAyudaDiagnostica { TipoEstudio = rdrIt["Detalle"] as string };
                                break;
                        }

                        if (item != null)
                        {
                            item.NumeroItem = rdrIt.IsDBNull(rdrIt.GetOrdinal("NumeroItem")) ? 0 : rdrIt.GetInt32("NumeroItem");
                            item.Costo = rdrIt.IsDBNull(rdrIt.GetOrdinal("Costo")) ? 0 : rdrIt.GetDecimal("Costo");
                            items.Add(item);
                        }
                    }

                    o.Items = items;
                }

                return o;
            }
            catch (Exception ex)
            {
                Logger.Log($"RepositorioOrdenMySql.BuscarPorId error: {ex}");
                throw;
            }
        }
    }
}
