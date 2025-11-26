using Clinica.Application.OutputPorts;
using Clinica.Models;
using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using Clinica.Infrastructure.Persistence;

namespace Clinica.Infrastructure.Adapters
{
    public class RepositorioUsuarioMySql : IRepositorioUsuario
    {
        private readonly string _connString;
        public RepositorioUsuarioMySql(string connString)
        {
            _connString = connString;
            DatabaseHelper.EnsureDatabaseExists(_connString);
        }

        public bool Agregar(Usuario usuario)
        {
            using var conn = new MySqlConnection(_connString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Usuario (Cedula, NombreCompleto, Telefono, Direccion, CorreoElectronico, FechaNacimiento, NombreUsuario, Contrasena, Rol) VALUES (@ced, @nom, @tel, @dir, @corr, @fn, @nuser, @pwd, @rol)";
            cmd.Parameters.AddWithValue("@ced", usuario.Cedula);
            cmd.Parameters.AddWithValue("@nom", usuario.NombreCompleto);
            cmd.Parameters.AddWithValue("@tel", usuario.Telefono);
            cmd.Parameters.AddWithValue("@dir", usuario.Direccion);
            cmd.Parameters.AddWithValue("@corr", usuario.CorreoElectronico);
            cmd.Parameters.AddWithValue("@fn", usuario.FechaNacimiento);
            cmd.Parameters.AddWithValue("@nuser", usuario.NombreUsuario);
            cmd.Parameters.AddWithValue("@pwd", usuario.Contrasena);
            cmd.Parameters.AddWithValue("@rol", (int)usuario.Rol);

            return cmd.ExecuteNonQuery() > 0;
        }

        public Usuario BuscarPorNombreUsuario(string nombreUsuario)
        {
            using var conn = new MySqlConnection(_connString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Usuario WHERE NombreUsuario = @nuser LIMIT 1";
            cmd.Parameters.AddWithValue("@nuser", nombreUsuario);
            using var rdr = cmd.ExecuteReader();
            if (!rdr.Read()) return null;

            return new Usuario
            {
                Cedula = rdr["Cedula"] as string,
                NombreCompleto = rdr["NombreCompleto"] as string,
                Telefono = rdr["Telefono"] as string,
                Direccion = rdr["Direccion"] as string,
                CorreoElectronico = rdr["CorreoElectronico"] as string,
                FechaNacimiento = rdr.IsDBNull(rdr.GetOrdinal("FechaNacimiento")) ? DateTime.MinValue : rdr.GetDateTime("FechaNacimiento"),
                NombreUsuario = rdr["NombreUsuario"] as string,
                Contrasena = rdr["Contrasena"] as string,
                Rol = (RolUsuario) (rdr.IsDBNull(rdr.GetOrdinal("Rol")) ? 0 : rdr.GetInt32("Rol"))
            };
        }
    }
}
