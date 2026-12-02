    using CRUDCORE.Models;
    using System.Data.SqlClient;
    using System.Data;

    namespace CRUDCORE.Datos
    {
        public class ContactoDatos
        {

            public List<ContactoModel> Listar()
            {

                var oLista = new List<ContactoModel>();

                var cn = new Conexion();

                using (var conexion = new SqlConnection(cn.getCadenaSQL()))
                {
                    conexion.Open();
                    SqlCommand cmd = new SqlCommand("sp_Listar", conexion);
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (var dr = cmd.ExecuteReader())
                    {

                        while (dr.Read())
                        {
                            oLista.Add(new ContactoModel()
                            {
                                IdContacto = Convert.ToInt32(dr["IdContacto"]),
                                Nombre = dr["Nombre"].ToString(),
                                Telefono = dr["Telefono"].ToString(),
                                Correo = dr["Correo"].ToString(),
                                // NUEVO: mapear la columna recién agregada
                                MostrarEnPrincipal = dr["MostrarEnPrincipal"] != DBNull.Value
                                                     && Convert.ToBoolean(dr["MostrarEnPrincipal"]),



                                TituloIncidente = dr["TituloIncidente"].ToString(),
                                Descripcion = dr["Descripcion"].ToString(),
                                Lugar = dr["Lugar"].ToString(),
                                Fecha = dr["Fecha"] != DBNull.Value ? Convert.ToDateTime(dr["Fecha"]) : DateTime.MinValue,
                                Evidencia = dr["Evidencia"].ToString()


                            });

                        }
                    }
                }

                return oLista;
            }

            public ContactoModel Obtener(int IdContacto)
            {

                var oContacto = new ContactoModel();

                var cn = new Conexion();

                using (var conexion = new SqlConnection(cn.getCadenaSQL()))
                {
                    conexion.Open();
                    SqlCommand cmd = new SqlCommand("sp_Obtener", conexion);
                    cmd.Parameters.AddWithValue("IdContacto", IdContacto);
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (var dr = cmd.ExecuteReader())
                    {

                        while (dr.Read())
                        {
                            oContacto.IdContacto = Convert.ToInt32(dr["IdContacto"]);
                            oContacto.Nombre = dr["Nombre"].ToString();
                            oContacto.Telefono = dr["Telefono"].ToString();
                            oContacto.Correo = dr["Correo"].ToString();
                            // NUEVO: mapear la columna recién agregada
                            oContacto.MostrarEnPrincipal = dr["MostrarEnPrincipal"] != DBNull.Value
                                                           && Convert.ToBoolean(dr["MostrarEnPrincipal"]);

                            oContacto.TituloIncidente = dr["TituloIncidente"].ToString();
                            oContacto.Descripcion = dr["Descripcion"].ToString();
                            oContacto.Lugar = dr["Lugar"].ToString();
                            oContacto.Fecha = dr["Fecha"] != DBNull.Value ? Convert.ToDateTime(dr["Fecha"]) : DateTime.MinValue;
                            oContacto.Evidencia = dr["Evidencia"].ToString();

                        }
                    }
                }
                return oContacto;
            }

            public bool Guardar(ContactoModel ocontacto)
            {
                bool rpta;

                try
                {
                    var cn = new Conexion();

                    using (var conexion = new SqlConnection(cn.getCadenaSQL()))
                    {
                        conexion.Open();
                        SqlCommand cmd = new SqlCommand("sp_Guardar", conexion);
                        cmd.Parameters.AddWithValue("Nombre", ocontacto.Nombre);
                        cmd.Parameters.AddWithValue("Telefono", ocontacto.Telefono);
                        cmd.Parameters.AddWithValue("Correo", ocontacto.Correo);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("TituloIncidente", ocontacto.TituloIncidente);
                        cmd.Parameters.AddWithValue("Descripcion", ocontacto.Descripcion);
                        cmd.Parameters.AddWithValue("Lugar", ocontacto.Lugar);
                        cmd.Parameters.AddWithValue("Fecha", ocontacto.Fecha);
                        cmd.Parameters.AddWithValue("Evidencia", ocontacto.Evidencia ?? "");

                        cmd.ExecuteNonQuery();
                    }
                    rpta = true;


                }
                catch (Exception e)
                {

                    string error = e.Message;
                    rpta = false;
                }



                return rpta;
            }


            public bool Editar(ContactoModel ocontacto)
            {
                bool rpta;

                try
                {
                    var cn = new Conexion();

                    using (var conexion = new SqlConnection(cn.getCadenaSQL()))
                    {
                        conexion.Open();
                        SqlCommand cmd = new SqlCommand("sp_Editar", conexion);
                        cmd.Parameters.AddWithValue("IdContacto", ocontacto.IdContacto);
                        cmd.Parameters.AddWithValue("Nombre", ocontacto.Nombre);
                        cmd.Parameters.AddWithValue("Telefono", ocontacto.Telefono);
                        cmd.Parameters.AddWithValue("Correo", ocontacto.Correo);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("TituloIncidente", ocontacto.TituloIncidente);
                        cmd.Parameters.AddWithValue("Descripcion", ocontacto.Descripcion);
                        cmd.Parameters.AddWithValue("Lugar", ocontacto.Lugar);
                        cmd.Parameters.AddWithValue("Fecha", ocontacto.Fecha);
                        cmd.Parameters.AddWithValue("Evidencia", ocontacto.Evidencia ?? "");


                        cmd.ExecuteNonQuery();
                    }
                    rpta = true;


                }
                catch (Exception e)
                {

                    string error = e.Message;
                    rpta = false;
                }
                return rpta;
            }

            public bool Eliminar(int IdContacto)
            {
                bool rpta;

                try
                {
                    var cn = new Conexion();

                    using (var conexion = new SqlConnection(cn.getCadenaSQL()))
                    {
                        conexion.Open();
                        SqlCommand cmd = new SqlCommand("sp_Eliminar", conexion);
                        cmd.Parameters.AddWithValue("IdContacto", IdContacto);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.ExecuteNonQuery();
                    }
                    rpta = true;


                }
                catch (Exception e)
                {
                    string error = e.Message;
                    rpta = false;
                }
                return rpta;
            }

            // NUEVO: encender/apagar MostrarEnPrincipal directamente en la BD
            public bool SetMostrarEnPrincipal(int idContacto, bool on)
            {
                bool ok = false;
                var cn = new Conexion();
                using (var con = new SqlConnection(cn.getCadenaSQL()))
                {
                    con.Open();
                    using var cmd = new SqlCommand("UPDATE CONTACTO SET MostrarEnPrincipal=@on WHERE IdContacto=@id", con);
                    cmd.Parameters.AddWithValue("@on", on);
                    cmd.Parameters.AddWithValue("@id", idContacto);
                    ok = cmd.ExecuteNonQuery() > 0;
                }
                return ok;
            }

        }
    }
