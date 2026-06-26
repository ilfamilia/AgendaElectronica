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
    }
}