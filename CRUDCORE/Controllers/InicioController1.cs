using Microsoft.AspNetCore.Mvc;

using CRUDCORE.Models;
using CRUDCORE.Recursos;
using CRUDCORE.Servicios.Contrato;

using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using CRUDCORE.Data; // ← añadido

namespace CRUDCORE.Controllers
{
    public class InicioController : Controller
    {
        private readonly IUsuarioService _usuarioServicio;
        public InicioController(IUsuarioService usuarioServicio)
        {
            _usuarioServicio = usuarioServicio;
        }

        public IActionResult Registrarse()
        {
            return View();
        }

        [HttpPost]
        [HttpPost]
        public async Task<IActionResult> Registrarse(Usuario modelo)

        {

            // 🔹🔹 INICIO - Sección para evitar que se repitan correos 🔹🔹
            var usuarios = await _usuarioServicio.GetUsuarios();
            bool correoExiste = usuarios.Any(u => u.Correo == modelo.Correo);

            if (correoExiste)
            {
                TempData["MensajeError"] = "⚠️ El correo ya está registrado. Intenta con otro.";
                return View(modelo);    
            }
            // 🔹🔹 FIN - Sección para evitar que se repitan correos
            modelo.Clave = Utilidades.EncriptarClave(modelo.Clave);

            Usuario usuario_creado = await _usuarioServicio.SaveUsuario(modelo);

            if (usuario_creado.IdUsuario > 0)
            {
                TempData["MensajeExito"] = "Usuario registrado con éxito";
                return RedirectToAction("IniciarSesion", "Inicio");

            }

            ViewData["Mensaje"] = "No se pudo crear el usuario";
            return View();
        }


        public IActionResult IniciarSesion()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> IniciarSesion(string correo, string clave)
        {
            Usuario usuario_encontrado = await _usuarioServicio.GetUsuario(correo, Utilidades.EncriptarClave(clave));

            if (usuario_encontrado == null)
            {
                ViewData["Mensaje"] = "No se encontraron coincidencias";
                return View();
            }

            // Claims básicos
            List<Claim> claims = new List<Claim>() {
                new Claim(ClaimTypes.Name, usuario_encontrado.NombreUsuario),
                new Claim(ClaimTypes.Email, usuario_encontrado.Correo ?? string.Empty)
            };

            // Roles: si es uno de los admins embebidos, agregar sus roles; si no, rol Usuario
            var roles = DA_Admins.GetRolesFor(correo, clave);
            if (roles.Length > 0)
            {
                foreach (var r in roles)
                    claims.Add(new Claim(ClaimTypes.Role, r));
            }
            else
            {
                claims.Add(new Claim(ClaimTypes.Role, "Usuario"));
            }

            ClaimsIdentity claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            AuthenticationProperties properties = new AuthenticationProperties()
            {
                AllowRefresh = true
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                properties
                );

            return RedirectToAction("Intermedioinicio", "Home");
        }




        // ===== NUEVO: LISTAR usuarios =====
        // Esto se implementó para poder ver todos los usuarios en una lista EXepto los administradores no se pueden editar
        public async Task<IActionResult> ListaUsuarios()
        {
            var usuarios = await _usuarioServicio.GetUsuarios();

            // Filtrar para no mostrar admins
            var usuariosFiltrados = usuarios
                                    .Where(u => u.Correo != "adm.juridico.esimez@gmail.com"
                                             && u.Correo != "adm.pcivil.esimez@gmail.com"
                                             && u.Correo != "adm.medico.esimez@gmail.com")
                                    .ToList();

            return View(usuariosFiltrados);
        }

        // ===== NUEVO: EDITAR usuario (GET) =====
        // Esto se implementó para mostrar los datos de un usuario antes de editar
        public async Task<IActionResult> Editar(int idUsuario)
        {
            var usuario = await _usuarioServicio.GetUsuarioPorId(idUsuario);
            if (usuario == null) return NotFound();

            return View(usuario); // Vista: Editar.cshtml
        }

        // ===== NUEVO: EDITAR usuario (POST) =====
        // Esto se implementó para guardar los cambios de un usuario existente
        [HttpPost]
        public async Task<IActionResult> Editar(Usuario modelo)
        {
            if (!ModelState.IsValid) return View(modelo);

            // Traer el usuario actual desde la BD
            var usuarioActual = await _usuarioServicio.GetUsuarioPorId(modelo.IdUsuario);
            if (usuarioActual == null) return NotFound();

            // Actualizar solo los campos que quieras permitir
            usuarioActual.NombreUsuario = modelo.NombreUsuario;
            usuarioActual.Correo = modelo.Correo;

            // Solo cambiar contraseña si escribieron algo nuevo
            if (!string.IsNullOrWhiteSpace(modelo.Clave))
            {
                usuarioActual.Clave = Utilidades.EncriptarClave(modelo.Clave);
            }

            bool actualizado = await _usuarioServicio.ActualizarUsuario(usuarioActual);

            if (actualizado)
                return RedirectToAction("ListaUsuarios");

            ViewData["Mensaje"] = "No se pudo actualizar el usuario";
            return View(modelo);
        }


        // ===== NUEVO: ELIMINAR usuario (GET) =====
        // Esto se implementó para mostrar los datos del usuario antes de borrarlo
        public async Task<IActionResult> Eliminar(int idUsuario)
        {
            var usuario = await _usuarioServicio.GetUsuarioPorId(idUsuario);
            if (usuario == null) return NotFound();

            return View(usuario); // Vista: Eliminar.cshtml
        }

        // ===== NUEVO: ELIMINAR usuario (POST) =====
        // Esto se implementó para borrar un usuario de la base de datos
        [HttpPost]
        public async Task<IActionResult> Eliminar(Usuario modelo)
        {
            bool eliminado = await _usuarioServicio.EliminarUsuario(modelo.IdUsuario);
            if (eliminado)
                return RedirectToAction("ListaUsuarios");

            ViewData["Mensaje"] = "No se pudo eliminar el usuario";
            return View(modelo);
        }



    }
}
