using Clinica.Application.OutputPorts;
using Clinica.Models;
using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;

namespace Clinica.Infrastructure.Adapters
{
    public class RepositorioPacienteMySql : IRepositorioPaciente
    {
        private readonly string _connString;
        public RepositorioPacienteMySql(string connString)
        {
            _connString = connString;
            Infrastructure.Persistence.DatabaseHelper.EnsureDatabaseExists(_connString);
        }

        public bool Agregar(Paciente paciente)
        {
            using var conn = new MySqlConnection(_connString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Paciente (Cedula, NombreCompleto, Telefono, Direccion, CorreoElectronico, FechaNacimiento, Genero, ContactoNombre, ContactoTelefono, ContactoParentesco, SeguroAseguradora, SeguroPoliza, SeguroVigencia, SeguroActivo) VALUES (@ced, @nom, @tel, @dir, @corr, @fn, @gen, @cnom, @ctel, @cpar, @aseg, @pol, @vig, @act)";
            cmd.Parameters.AddWithValue("@ced", paciente.Cedula);
            cmd.Parameters.AddWithValue("@nom", paciente.NombreCompleto);
            cmd.Parameters.AddWithValue("@tel", paciente.Telefono);
            cmd.Parameters.AddWithValue("@dir", paciente.Direccion);
            cmd.Parameters.AddWithValue("@corr", paciente.CorreoElectronico);
            cmd.Parameters.AddWithValue("@fn", paciente.FechaNacimiento);
            cmd.Parameters.AddWithValue("@gen", (int)paciente.Genero);
            cmd.Parameters.AddWithValue("@cnom", paciente.ContactoEmergencia?.NombreCompleto);
            cmd.Parameters.AddWithValue("@ctel", paciente.ContactoEmergencia?.Telefono);
            cmd.Parameters.AddWithValue("@cpar", paciente.ContactoEmergencia?.Parentesco);
            cmd.Parameters.AddWithValue("@aseg", paciente.Seguro?.NombreAseguradora);
            cmd.Parameters.AddWithValue("@pol", paciente.Seguro?.NumeroPoliza);
            cmd.Parameters.AddWithValue("@vig", paciente.Seguro?.VigenteHasta);
            cmd.Parameters.AddWithValue("@act", paciente.Seguro?.Activo);

            return cmd.ExecuteNonQuery() > 0;
        }

        public Paciente BuscarPorCedula(string cedula)
        {
            using var conn = new MySqlConnection(_connString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Paciente WHERE Cedula = @ced LIMIT 1";
            cmd.Parameters.AddWithValue("@ced", cedula);
            using var rdr = cmd.ExecuteReader();
            if (!rdr.Read()) return null;

            var p = new Paciente
            {
                Cedula = rdr.GetString("Cedula"),
                NombreCompleto = rdr.GetString("NombreCompleto"),
                Telefono = rdr["Telefono"] as string,
                Direccion = rdr["Direccion"] as string,
                CorreoElectronico = rdr["CorreoElectronico"] as string,
                FechaNacimiento = rdr.GetDateTime("FechaNacimiento"),
                Genero = (Genero)rdr.GetInt32("Genero")
            };

            p.ContactoEmergencia = new Contacto
            {
                NombreCompleto = rdr["ContactoNombre"] as string,
                Telefono = rdr["ContactoTelefono"] as string,
                Parentesco = rdr["ContactoParentesco"] as string
            };

            p.Seguro = new SeguroMedico
            {
                NombreAseguradora = rdr["SeguroAseguradora"] as string,
                NumeroPoliza = rdr["SeguroPoliza"] as string,
                VigenteHasta = rdr.IsDBNull(rdr.GetOrdinal("SeguroVigencia")) ? DateTime.MinValue : rdr.GetDateTime("SeguroVigencia"),
                Activo = !rdr.IsDBNull(rdr.GetOrdinal("SeguroActivo")) && Convert.ToBoolean(rdr["SeguroActivo"]) 
            };

            return p;
        }

        public bool Actualizar(Paciente paciente)
        {
            using var conn = new MySqlConnection(_connString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Paciente SET NombreCompleto=@nom, Telefono=@tel, Direccion=@dir, CorreoElectronico=@corr, FechaNacimiento=@fn, Genero=@gen, ContactoNombre=@cnom, ContactoTelefono=@ctel, ContactoParentesco=@cpar, SeguroAseguradora=@aseg, SeguroPoliza=@pol, SeguroVigencia=@vig, SeguroActivo=@act WHERE Cedula=@ced";
            cmd.Parameters.AddWithValue("@ced", paciente.Cedula);
            cmd.Parameters.AddWithValue("@nom", paciente.NombreCompleto);
            cmd.Parameters.AddWithValue("@tel", paciente.Telefono);
            cmd.Parameters.AddWithValue("@dir", paciente.Direccion);
            cmd.Parameters.AddWithValue("@corr", paciente.CorreoElectronico);
            cmd.Parameters.AddWithValue("@fn", paciente.FechaNacimiento);
            cmd.Parameters.AddWithValue("@gen", (int)paciente.Genero);
            cmd.Parameters.AddWithValue("@cnom", paciente.ContactoEmergencia?.NombreCompleto);
            cmd.Parameters.AddWithValue("@ctel", paciente.ContactoEmergencia?.Telefono);
            cmd.Parameters.AddWithValue("@cpar", paciente.ContactoEmergencia?.Parentesco);
            cmd.Parameters.AddWithValue("@aseg", paciente.Seguro?.NombreAseguradora);
            cmd.Parameters.AddWithValue("@pol", paciente.Seguro?.NumeroPoliza);
            cmd.Parameters.AddWithValue("@vig", paciente.Seguro?.VigenteHasta);
            cmd.Parameters.AddWithValue("@act", paciente.Seguro?.Activo);

            return cmd.ExecuteNonQuery() > 0;
        }
    }
}