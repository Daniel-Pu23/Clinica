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
            using var tran = conn.BeginTransaction();
            try
            {
                var cmd = conn.CreateCommand();
                cmd.Transaction = tran;
                cmd.CommandText = "INSERT INTO HistoriaClinica (Id, PacienteCedula, Descripcion, FechaCreacion, FechaCierre) VALUES (@id, @pced, @desc, @fc, @fclose)";
                cmd.Parameters.AddWithValue("@id", historia.Id.ToString());
                cmd.Parameters.AddWithValue("@pced", historia.Paciente?.Cedula);
                cmd.Parameters.AddWithValue("@desc", string.Join("\n", historia.RegistrosMedicos?.ConvertAll(r => r.Diagnostico ?? string.Empty)));
                cmd.Parameters.AddWithValue("@fc", historia.FechaCreacion);
                cmd.Parameters.AddWithValue("@fclose", (object)historia.FechaCierre ?? DBNull.Value);
                cmd.ExecuteNonQuery();

                // insert registros
                foreach (var r in historia.RegistrosMedicos)
                {
                    var cmdR = conn.CreateCommand();
                    cmdR.Transaction = tran;
                    cmdR.CommandText = "INSERT INTO RegistroMedico (Id, HistoriaId, PacienteCedula, ProfesionalCedula, FechaRegistro, Diagnostico, Tratamiento, Observaciones) VALUES (@id, @hid, @pced, @prof, @fr, @diag, @trat, @obs)";
                    cmdR.Parameters.AddWithValue("@id", r.Id.ToString());
                    cmdR.Parameters.AddWithValue("@hid", historia.Id.ToString());
                    cmdR.Parameters.AddWithValue("@pced", r.Paciente?.Cedula);
                    cmdR.Parameters.AddWithValue("@prof", r.Profesional?.Cedula);
                    cmdR.Parameters.AddWithValue("@fr", r.FechaRegistro);
                    cmdR.Parameters.AddWithValue("@diag", r.Diagnostico);
                    cmdR.Parameters.AddWithValue("@trat", r.Tratamiento);
                    cmdR.Parameters.AddWithValue("@obs", r.Observaciones);
                    cmdR.ExecuteNonQuery();
                }

                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        public List<HistoriaClinica> ObtenerTodas()
        {
            var list = new List<HistoriaClinica>();
            using var conn = new MySqlConnection(_connString);
            conn.Open();

            // load historias
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM HistoriaClinica";
            using var rdr = cmd.ExecuteReader();
            var historias = new List<HistoriaClinica>();
            while (rdr.Read())
            {
                var h = new HistoriaClinica
                {
                    Id = Guid.Parse(rdr.GetString("Id")),
                    FechaCreacion = rdr.IsDBNull(rdr.GetOrdinal("FechaCreacion")) ? DateTime.MinValue : rdr.GetDateTime("FechaCreacion"),
                    FechaCierre = rdr.IsDBNull(rdr.GetOrdinal("FechaCierre")) ? (DateTime?)null : rdr.GetDateTime("FechaCierre")
                };

                if (!rdr.IsDBNull(rdr.GetOrdinal("PacienteCedula")))
                {
                    h.Paciente = new Paciente { Cedula = rdr["PacienteCedula"] as string };
                }

                historias.Add(h);
            }

            // load registros and attach
            var cmdR = conn.CreateCommand();
            cmdR.CommandText = "SELECT * FROM RegistroMedico";
            using var rdrR = cmdR.ExecuteReader();
            var registros = new List<RegistroMedico>();
            while (rdrR.Read())
            {
                var r = new RegistroMedico
                {
                    Id = Guid.Parse(rdrR.GetString("Id")),
                    FechaRegistro = rdrR.IsDBNull(rdrR.GetOrdinal("FechaRegistro")) ? DateTime.MinValue : rdrR.GetDateTime("FechaRegistro"),
                    Diagnostico = rdrR["Diagnostico"] as string,
                    Tratamiento = rdrR["Tratamiento"] as string,
                    Observaciones = rdrR["Observaciones"] as string
                };

                if (!rdrR.IsDBNull(rdrR.GetOrdinal("PacienteCedula")))
                    r.Paciente = new Paciente { Cedula = rdrR["PacienteCedula"] as string };

                if (!rdrR.IsDBNull(rdrR.GetOrdinal("ProfesionalCedula")))
                    r.Profesional = new Usuario { Cedula = rdrR["ProfesionalCedula"] as string };

                // attach historia id via a dynamic read
                var historiaId = rdrR["HistoriaId"] as string;
                if (!string.IsNullOrWhiteSpace(historiaId))
                {
                    // temporarily reuse Observaciones to store historia id? no, we'll map later by reading
                }

                registros.Add(r);
            }

            // Because we didn't carry HistoriaId in registro objects above, let's fetch again per historia to be precise
            foreach (var h in historias)
            {
                var lista = new List<RegistroMedico>();
                var cmdFor = conn.CreateCommand();
                cmdFor.CommandText = "SELECT * FROM RegistroMedico WHERE HistoriaId = @hid";
                cmdFor.Parameters.AddWithValue("@hid", h.Id.ToString());
                using var rdr2 = cmdFor.ExecuteReader();
                while (rdr2.Read())
                {
                    var r = new RegistroMedico
                    {
                        Id = Guid.Parse(rdr2.GetString("Id")),
                        FechaRegistro = rdr2.IsDBNull(rdr2.GetOrdinal("FechaRegistro")) ? DateTime.MinValue : rdr2.GetDateTime("FechaRegistro"),
                        Diagnostico = rdr2["Diagnostico"] as string,
                        Tratamiento = rdr2["Tratamiento"] as string,
                        Observaciones = rdr2["Observaciones"] as string
                    };

                    if (!rdr2.IsDBNull(rdr2.GetOrdinal("PacienteCedula")))
                        r.Paciente = new Paciente { Cedula = rdr2["PacienteCedula"] as string };

                    if (!rdr2.IsDBNull(rdr2.GetOrdinal("ProfesionalCedula")))
                        r.Profesional = new Usuario { Cedula = rdr2["ProfesionalCedula"] as string };

                    lista.Add(r);
                }

                h.RegistrosMedicos = lista;
            }

            return historias;
        }

        public bool Actualizar(HistoriaClinica historia)
        {
            using var conn = new MySqlConnection(_connString);
            conn.Open();
            using var tran = conn.BeginTransaction();
            try
            {
                var cmd = conn.CreateCommand();
                cmd.Transaction = tran;
                cmd.CommandText = "UPDATE HistoriaClinica SET PacienteCedula=@pced, Descripcion=@desc, FechaCreacion=@fc, FechaCierre=@fclose WHERE Id=@id";
                cmd.Parameters.AddWithValue("@id", historia.Id.ToString());
                cmd.Parameters.AddWithValue("@pced", historia.Paciente?.Cedula);
                cmd.Parameters.AddWithValue("@desc", string.Join("\n", historia.RegistrosMedicos?.ConvertAll(r => r.Diagnostico ?? string.Empty)));
                cmd.Parameters.AddWithValue("@fc", historia.FechaCreacion);
                cmd.Parameters.AddWithValue("@fclose", (object)historia.FechaCierre ?? DBNull.Value);
                cmd.ExecuteNonQuery();

                // update registros: simple approach - delete existing registros for historia and re-insert
                var del = conn.CreateCommand();
                del.Transaction = tran;
                del.CommandText = "DELETE FROM RegistroMedico WHERE HistoriaId = @hid";
                del.Parameters.AddWithValue("@hid", historia.Id.ToString());
                del.ExecuteNonQuery();

                foreach (var r in historia.RegistrosMedicos)
                {
                    var cmdR = conn.CreateCommand();
                    cmdR.Transaction = tran;
                    cmdR.CommandText = "INSERT INTO RegistroMedico (Id, HistoriaId, PacienteCedula, ProfesionalCedula, FechaRegistro, Diagnostico, Tratamiento, Observaciones) VALUES (@id, @hid, @pced, @prof, @fr, @diag, @trat, @obs)";
                    cmdR.Parameters.AddWithValue("@id", r.Id.ToString());
                    cmdR.Parameters.AddWithValue("@hid", historia.Id.ToString());
                    cmdR.Parameters.AddWithValue("@pced", r.Paciente?.Cedula);
                    cmdR.Parameters.AddWithValue("@prof", r.Profesional?.Cedula);
                    cmdR.Parameters.AddWithValue("@fr", r.FechaRegistro);
                    cmdR.Parameters.AddWithValue("@diag", r.Diagnostico);
                    cmdR.Parameters.AddWithValue("@trat", r.Tratamiento);
                    cmdR.Parameters.AddWithValue("@obs", r.Observaciones);
                    cmdR.ExecuteNonQuery();
                }

                tran.Commit();
                return true;
            }
            catch
            {
                tran.Rollback();
                return false;
            }
        }
    }
}
