using CRUDCORE.Models;
using CRUDCORE.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace CRUDCORE.Controllers
{
    public class EmailController : Controller
    {
        private readonly IEmailSender _emailSender;

        public EmailController(IEmailSender emailSender)
        {
            _emailSender = emailSender;
        }

        // GET: mostrar la vista inicialmente
        public IActionResult Index()
        {
            return View();
        }

        // POST: enviar correo
        [HttpPost]
        public async Task<IActionResult> Index(EmailViewModel model)
        {
            if (ModelState.IsValid)
            {

                if (string.IsNullOrWhiteSpace(model.To) ||
    string.IsNullOrWhiteSpace(model.Subject) ||
    string.IsNullOrWhiteSpace(model.Body))
                {
                    ViewBag.Error = "Por favor completa todos los campos solicitados.";
                    return View(model);
                }






                await _emailSender.SendEmailAsync(model.To, model.Subject, model.Body);
                ViewBag.Message = "Correo enviado exitosamente";
            }

            return View(model);
        }
    }
}
