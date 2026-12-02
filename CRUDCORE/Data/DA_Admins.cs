    namespace CRUDCORE.Data
    {
        /// <summary>
        /// Admins embebidos (en memoria) con sus roles.
        /// No toca la BD existente.
        /// </summary>
        public static class DA_Admins
        {
            // (correo, clave) => roles
            private static readonly (string Correo, string Clave, string[] Roles)[] _admins = new[]
            {
                ("adm.pcivil.esimez@gmail.com", "ContraCivil123",  new []{ "Administrador", "AdministradorPCivil" }),
                ("adm.medico.esimez@gmail.com",  "ContraMedico456", new []{ "Administrador", "AdministradorMedico" }),
                ("adm.juridico.esimez@gmail.com","ContraJuridico789", new []{ "Administrador", "AdministradorJuridico" }),
            };
        
            /// <summary>
            /// Devuelve los roles si (correo, clave) coincide con un admin embebido; si no, arreglo vacío.
            /// </summary>
            public static string[] GetRolesFor(string correo, string clave)
            {
                foreach (var a in _admins)
                {
                    if (string.Equals(a.Correo, correo, System.StringComparison.OrdinalIgnoreCase) && a.Clave == clave)
                        return a.Roles;
                }
                return System.Array.Empty<string>();
            }
        }
    }
