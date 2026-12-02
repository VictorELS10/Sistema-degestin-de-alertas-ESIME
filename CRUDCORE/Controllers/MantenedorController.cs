using Microsoft.AspNetCore.Mvc;
using CRUDCORE.Datos;
using Microsoft.AspNetCore.Authorization;
using CRUDCORE.Models;
using System.Security.Claims;
using System.IO;
using Microsoft.AspNetCore.Http;
using CRUDCORE.Servicios;
using CRUDCORE.Servicios.Contrato; // Asegúrate de tener esto para IUsuarioService
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace CRUDCORE.Controllers
{
    [Authorize]
    public class MantenedorController : Controller
    {
        private readonly ContactoDatos _ContactoDatos;
        private readonly IEmailSender _emailSender;
        private readonly IUsuarioService _usuarioService; // <-- agregado

        // ===== Constructor con inyección de EmailSender y UsuarioService =====
        public MantenedorController(IEmailSender emailSender, IUsuarioService usuarioService)
        {
            _ContactoDatos = new ContactoDatos();
            _emailSender = emailSender;
            _usuarioService = usuarioService; // <-- inyección
        }

        // ===== Helpers mínimos =====
        private bool EsAdmin() => User.IsInRole("Administrador");
        private string CorreoActual()
        {
            return User.FindFirstValue(ClaimTypes.Email) ?? User.Identity?.Name;
        }

        // ===== Listar todas las alertas =====
        public IActionResult Listar()
        {
            var oLista = _ContactoDatos.Listar();

            if (!EsAdmin())
            {
                var correo = CorreoActual();
                if (!string.IsNullOrWhiteSpace(correo))
                    oLista = oLista.Where(c => c.Correo == correo).ToList();
                else
                    oLista = new List<ContactoModel>();
            }




            // 🔍🔹 INICIO: CUADRO DE BÚSQUEDA AMIGABLE
            if (!string.IsNullOrEmpty(Request.Query["search"]))
            {
                string search = Request.Query["search"].ToString().Trim().ToLower();

                string Normalize(string texto)
                {
                    if (string.IsNullOrWhiteSpace(texto)) return "";
                    var normalized = texto.Normalize(System.Text.NormalizationForm.FormD);
                    var sb = new System.Text.StringBuilder();
                    foreach (var ch in normalized)
                    {
                        var uc = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(ch);
                        if (uc != System.Globalization.UnicodeCategory.NonSpacingMark)
                            sb.Append(ch);
                    }
                    return sb.ToString().Normalize(System.Text.NormalizationForm.FormC);
                }

                search = Normalize(search);

                oLista = oLista.Where(c =>
                    Normalize(c.TituloIncidente ?? "").ToLower().Contains(search) ||
                    Normalize(c.Descripcion ?? "").ToLower().Contains(search) ||
                    Normalize(c.Lugar ?? "").ToLower().Contains(search) ||
                    Normalize(c.Nombre ?? "").ToLower().Contains(search) ||
                    Normalize(c.Telefono ?? "").ToLower().Contains(search)
                ).ToList();
            }
            // 🔍🔹 FIN: CUADRO DE BÚSQUEDA AMIGABLE


            return View(oLista);


        }

        // ===== Listar alertas propias =====
        [Authorize]
        public IActionResult Propio()
        {
            var correo = CorreoActual();
            if (string.IsNullOrWhiteSpace(correo))
            {
                ViewBag.Mensaje = "No se encontró correo del usuario para filtrar.";
                return View(new List<ContactoModel>());
            }

            var oLista = _ContactoDatos.Listar()
                                       .Where(c => c.Correo == correo)
                                       .ToList();

            if (oLista.Count == 0)
                ViewBag.Mensaje = "No hay alertas tuyas (verifica que el campo 'Correo' de cada alerta sea tu correo).";

            return View(oLista);
        }

        // ===== Guardar alerta (GET) =====
        public IActionResult Guardar()
        {
            return View();
        }

        // ===== Guardar alerta (POST) =====
        [HttpPost]
        public async Task<IActionResult> Guardar(ContactoModel oContacto)
        {
            if (!ModelState.IsValid)
                return View(oContacto);

            if (!EsAdmin())
            {
                var correo = CorreoActual();
                if (string.IsNullOrWhiteSpace(correo))
                {
                    ModelState.AddModelError("", "No se pudo determinar el correo del usuario actual.");
                    return View(oContacto);
                }
                oContacto.Correo = correo;
            }

            var respuesta = _ContactoDatos.Guardar(oContacto);

            if (respuesta)
            {
                try
                {
                    string adminEmail = "usuario.alertas.zac@gmail.com";
                    string subject = "Nueva alerta creada";
                    string body = $"Se ha creado una nueva alerta por {oContacto.Correo}.<br><br>" +
                                  $"Área: {oContacto.Telefono}<br>" +
                                  $"Título: {oContacto.TituloIncidente}<br>" +
                                  $"Descripción: {oContacto.Descripcion}<br>" +
                                  $"Lugar: {oContacto.Lugar}<br>" +
                                  $"Fecha: {oContacto.Fecha.ToShortDateString()}<br>";

                    await _emailSender.SendEmailAsync(adminEmail, subject, body);

                    if (!string.IsNullOrWhiteSpace(oContacto.Telefono))
                    {
                        string area = oContacto.Telefono.Trim().ToLower();

                        if (area.Contains("jurídico") || area.Contains("juridico"))
                        {
                            string correoJuridico = "adm.juridico.esimez@gmail.com";
                            await _emailSender.SendEmailAsync(correoJuridico, subject, body);
                        }
                        else if (area.Contains("médico") || area.Contains("medico"))
                        {
                            string correoMedico = "adm.medico.esimez@gmail.com";
                            await _emailSender.SendEmailAsync(correoMedico, subject, body);
                        }
                        else if (area.Contains("protección civil") || area.Contains("proteccion civil"))
                        {
                            string correoPCivil = "adm.pcivil.esimez@gmail.com";
                            await _emailSender.SendEmailAsync(correoPCivil, subject, body);
                        }
                    }
                }
                catch { }

                return RedirectToAction("Listar");
            }
            else
                return View(oContacto);
        }

        // ===== Subir imagen al sistema al guardar la alerta=====
        [HttpPost]
        public async Task<IActionResult> SubirImagen(IFormFile archivo)
        {
            if (archivo != null && archivo.Length > 0)
            {
                var carpeta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "imagenes", "almacenamiento");
                if (!Directory.Exists(carpeta))
                    Directory.CreateDirectory(carpeta);

                var nombreArchivo = archivo.FileName;
                var rutaCompleta = Path.Combine(carpeta, nombreArchivo);

                using (var stream = new FileStream(rutaCompleta, FileMode.Create))
                {
                    await archivo.CopyToAsync(stream);
                }

                return Content(nombreArchivo);
            }

            return BadRequest("No se subió ningún archivo");
        }

        // ===== Editar alerta (GET) =====
        public IActionResult Editar(int IdContacto)
        {
            var ocontacto = _ContactoDatos.Obtener(IdContacto);
            if (ocontacto == null) return NotFound();

            if (!EsAdmin())
            {
                var correo = CorreoActual();
                if (string.IsNullOrWhiteSpace(correo) || ocontacto.Correo != correo)
                    return Forbid();
            }

            return View(ocontacto);
        }

        // ===== Editar alerta (POST) =====
        [HttpPost]
        public IActionResult Editar(ContactoModel oContacto, string EvidenciaOriginal)
        {
            if (!ModelState.IsValid) return View(oContacto);

            var actual = _ContactoDatos.Obtener(oContacto.IdContacto);
            if (actual == null) return NotFound();

            if (!EsAdmin())
            {
                var correo = CorreoActual();
                if (string.IsNullOrWhiteSpace(correo) || actual.Correo != correo)
                    return Forbid();

                oContacto.Correo = correo;
            }

            // Si no se seleccionó nueva imagen, conserva la original
            if (string.IsNullOrWhiteSpace(oContacto.Evidencia))
                oContacto.Evidencia = EvidenciaOriginal;

            var respuesta = _ContactoDatos.Editar(oContacto);

            if (respuesta)
                return RedirectToAction("Listar");
            else
                return View(oContacto);
        }

        // ===== Eliminar alerta (GET) =====
        public IActionResult Eliminar(int IdContacto)
        {
            var ocontacto = _ContactoDatos.Obtener(IdContacto);
            if (ocontacto == null) return NotFound();

            if (!EsAdmin())
            {
                var correo = CorreoActual();
                if (string.IsNullOrWhiteSpace(correo) || ocontacto.Correo != correo)
                    return Forbid();
            }

            return View(ocontacto);
        }

        // ===== Eliminar alerta (POST) =====
        [HttpPost]
        public IActionResult Eliminar(ContactoModel oContacto)
        {
            var actual = _ContactoDatos.Obtener(oContacto.IdContacto);
            if (actual == null) return NotFound();

            if (!EsAdmin())
            {
                var correo = CorreoActual();
                if (string.IsNullOrWhiteSpace(correo) || actual.Correo != correo)
                    return Forbid();
            }

            var respuesta = _ContactoDatos.Eliminar(oContacto.IdContacto);

            if (respuesta) return RedirectToAction("Listar");
            else return View();
        }




        // ===== Método privado para enviar correos a todos los usuarios =====
        private async Task EnviarCorreoATodosUsuarios(ContactoModel alerta)
        {
            if (alerta == null) return;

            if (alerta.MostrarEnPrincipal != false)

            {


                var usuarios = await _usuarioService.GetUsuarios();
                usuarios = usuarios.Where(u => !string.IsNullOrWhiteSpace(u.Correo)).ToList();

                string subject = $"[ALERTA] {alerta.TituloIncidente}";
                string body = $@"
                <p>Se ha publicado una nueva alerta en principal:</p>
                <p><strong>Título:</strong> {alerta.TituloIncidente}</p>
                <p><strong>Descripción:</strong> {alerta.Descripcion}</p>
                <p><strong>Lugar:</strong> {alerta.Lugar}</p>
                <p><strong>Fecha:</strong> {alerta.Fecha.ToString("g")}</p>";

                foreach (var u in usuarios)
                {
                    try
                    {
                        await _emailSender.SendEmailAsync(u.Correo, subject, body);
                    }
                    catch { }
                }


            }

        }

        // ===== Toggle MostrarEnPrincipal =====
        [HttpPost]
        [Authorize(Roles = "Administrador,AdministradorMedico,AdministradorPCivil,AdministradorJuridico")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleMostrarEnPrincipal(int idContacto, bool on)
        {
            _ContactoDatos.SetMostrarEnPrincipal(idContacto, on);

            if (on)
            {
                var alerta = _ContactoDatos.Obtener(idContacto);
                await EnviarCorreoATodosUsuarios(alerta);
            }

            return RedirectToAction("Listar");
        }

    }
}
