using AgendaElectronica.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace AgendaElectronica.Data
{
    public class ContactoDAL
    {
        private readonly Conexion conexion = new Conexion();

        public List<Contacto> Listar()
        {
            List<Contacto> contactos = new List<Contacto>();

            using (SqlConnection conexionSql = conexion.ObtenerConexion())
            {
                string consulta = @"SELECT 
                                        IdContacto,
                                        Nombre,
                                        Apellido,
                                        FechaNacimiento,
                                        Direccion,
                                        Genero,
                                        EstadoCivil,
                                        Movil,
                                        Telefono,
                                        Correo
                                    FROM Contactos
                                    ORDER BY IdContacto DESC";

                SqlCommand comando = new SqlCommand(consulta, conexionSql);

                conexionSql.Open();

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        Contacto contacto = new Contacto();

                        contacto.IdContacto = Convert.ToInt32(lector["IdContacto"]);
                        contacto.Nombre = lector["Nombre"].ToString();
                        contacto.Apellido = lector["Apellido"].ToString();
                        contacto.FechaNacimiento = Convert.ToDateTime(lector["FechaNacimiento"]);
                        contacto.Direccion = lector["Direccion"].ToString();
                        contacto.Genero = lector["Genero"].ToString();
                        contacto.EstadoCivil = lector["EstadoCivil"].ToString();
                        contacto.Movil = lector["Movil"].ToString();
                        contacto.Telefono = lector["Telefono"].ToString();
                        contacto.Correo = lector["Correo"].ToString();

                        contactos.Add(contacto);
                    }
                }
            }

            return contactos;
        }

        public void Insertar(Contacto contacto)
        {
            using (SqlConnection conexionSql = conexion.ObtenerConexion())
            {
                string consulta = @"INSERT INTO Contactos
                            (
                                Nombre,
                                Apellido,
                                FechaNacimiento,
                                Direccion,
                                Genero,
                                EstadoCivil,
                                Movil,
                                Telefono,
                                Correo
                            )
                            VALUES
                            (
                                @Nombre,
                                @Apellido,
                                @FechaNacimiento,
                                @Direccion,
                                @Genero,
                                @EstadoCivil,
                                @Movil,
                                @Telefono,
                                @Correo
                            )";

                SqlCommand comando = new SqlCommand(consulta, conexionSql);

                comando.Parameters.AddWithValue("@Nombre", contacto.Nombre);
                comando.Parameters.AddWithValue("@Apellido", contacto.Apellido);
                comando.Parameters.AddWithValue("@FechaNacimiento", contacto.FechaNacimiento);
                comando.Parameters.AddWithValue("@Direccion", ValorONulo(contacto.Direccion));
                comando.Parameters.AddWithValue("@Genero", contacto.Genero);
                comando.Parameters.AddWithValue("@EstadoCivil", contacto.EstadoCivil);
                comando.Parameters.AddWithValue("@Movil", ValorONulo(contacto.Movil));
                comando.Parameters.AddWithValue("@Telefono", ValorONulo(contacto.Telefono));
                comando.Parameters.AddWithValue("@Correo", ValorONulo(contacto.Correo));

                conexionSql.Open();
                comando.ExecuteNonQuery();
            }
        }

        public void Modificar(Contacto contacto)
        {
            using (SqlConnection conexionSql = conexion.ObtenerConexion())
            {
                string consulta = @"UPDATE Contactos
                            SET
                                Nombre = @Nombre,
                                Apellido = @Apellido,
                                FechaNacimiento = @FechaNacimiento,
                                Direccion = @Direccion,
                                Genero = @Genero,
                                EstadoCivil = @EstadoCivil,
                                Movil = @Movil,
                                Telefono = @Telefono,
                                Correo = @Correo
                            WHERE IdContacto = @IdContacto";

                SqlCommand comando = new SqlCommand(consulta, conexionSql);

                comando.Parameters.AddWithValue("@IdContacto", contacto.IdContacto);
                comando.Parameters.AddWithValue("@Nombre", contacto.Nombre);
                comando.Parameters.AddWithValue("@Apellido", contacto.Apellido);
                comando.Parameters.AddWithValue("@FechaNacimiento", contacto.FechaNacimiento);
                comando.Parameters.AddWithValue("@Direccion", ValorONulo(contacto.Direccion));
                comando.Parameters.AddWithValue("@Genero", contacto.Genero);
                comando.Parameters.AddWithValue("@EstadoCivil", contacto.EstadoCivil);
                comando.Parameters.AddWithValue("@Movil", ValorONulo(contacto.Movil));
                comando.Parameters.AddWithValue("@Telefono", ValorONulo(contacto.Telefono));
                comando.Parameters.AddWithValue("@Correo", ValorONulo(contacto.Correo));

                conexionSql.Open();
                comando.ExecuteNonQuery();
            }
        }

        public void Eliminar(int idContacto)
        {
            using (SqlConnection conexionSql = conexion.ObtenerConexion())
            {
                string consulta = @"DELETE FROM Contactos
                            WHERE IdContacto = @IdContacto";

                SqlCommand comando = new SqlCommand(consulta, conexionSql);

                comando.Parameters.AddWithValue("@IdContacto", idContacto);

                conexionSql.Open();
                comando.ExecuteNonQuery();
            }
        }

        public List<Contacto> Buscar(string texto)
        {
            List<Contacto> contactos = new List<Contacto>();

            using (SqlConnection conexionSql = conexion.ObtenerConexion())
            {
                string consulta = @"SELECT 
                                IdContacto,
                                Nombre,
                                Apellido,
                                FechaNacimiento,
                                Direccion,
                                Genero,
                                EstadoCivil,
                                Movil,
                                Telefono,
                                Correo
                            FROM Contactos
                            WHERE Nombre LIKE @Texto
                               OR Apellido LIKE @Texto
                               OR Movil LIKE @Texto
                               OR Telefono LIKE @Texto
                               OR Correo LIKE @Texto
                            ORDER BY IdContacto DESC";

                SqlCommand comando = new SqlCommand(consulta, conexionSql);

                comando.Parameters.AddWithValue("@Texto", "%" + texto + "%");

                conexionSql.Open();

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        Contacto contacto = new Contacto();

                        contacto.IdContacto = Convert.ToInt32(lector["IdContacto"]);
                        contacto.Nombre = lector["Nombre"].ToString();
                        contacto.Apellido = lector["Apellido"].ToString();
                        contacto.FechaNacimiento = Convert.ToDateTime(lector["FechaNacimiento"]);
                        contacto.Direccion = lector["Direccion"].ToString();
                        contacto.Genero = lector["Genero"].ToString();
                        contacto.EstadoCivil = lector["EstadoCivil"].ToString();
                        contacto.Movil = lector["Movil"].ToString();
                        contacto.Telefono = lector["Telefono"].ToString();
                        contacto.Correo = lector["Correo"].ToString();

                        contactos.Add(contacto);
                    }
                }
            }

            return contactos;
        }

        private object ValorONulo(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return DBNull.Value;
            }

            return texto;
        }
    }
}