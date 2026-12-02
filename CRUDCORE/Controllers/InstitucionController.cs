using CRUDCORE.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace CRUDCORE.Controllers
{
    public class InstitucionController : Controller
    {

        private readonly HttpClient _httpClient;

        public InstitucionController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7165/api");
        }

        public async Task<IActionResult> Index()
        {
            var response = await _httpClient.GetAsync("api/Instituciones/lista");


            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var Instituciones = JsonConvert.DeserializeObject<IEnumerable<InstitucionViewModel>>(content);
                return View("Index", Instituciones);
            }

            // Manejar el caso en que la solicitud HTTP no fue exitosa.
            return View(new List<InstitucionViewModel>()); // Puedes mostrar una vista vacía o un mensaje de error.
        }

        public async Task<IActionResult> Details(int id)
        {
            // Llamada al API de Instituciones en lugar de Productos
            var response = await _httpClient.GetAsync("api/Instituciones/verInstitucion?id={id}");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var institucion = JsonConvert.DeserializeObject<InstitucionViewModel>(content);

                // Devuelve la vista de detalles de la institución
                return View(institucion);
            }
            else
            {
                // Redirige al Index si no se encuentra la institución
                return RedirectToAction("Index");
            }
        }





        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(InstitucionViewModel institucion)
        {
            if (ModelState.IsValid)
            {
                var json = JsonConvert.SerializeObject(institucion);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("api/Instituciones/crearInstitucion", content);

                if (response.IsSuccessStatusCode)
                {
                    // Manejar el caso de creación exitosa.
                    return RedirectToAction("Index");
                }
                else
                {
                    // Manejar el caso de error en la solicitud POST, por ejemplo, mostrando un mensaje de error.
                    ModelState.AddModelError(string.Empty, "Error al crear el Institucion.");
                }
            }
            return View(institucion);
        }







        public async Task<IActionResult> Edit(int id)
        {
            var response = await _httpClient.GetAsync($"api/Instituciones/verInstitucion?id={id}");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var institucion = JsonConvert.DeserializeObject<InstitucionViewModel>(content);
                return View(institucion);
            }
            else
            {
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, InstitucionViewModel institucion)
        {
            if (ModelState.IsValid)
            {
                var json = JsonConvert.SerializeObject(institucion);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"api/Instituciones/editarInstitucion?id={id}", content);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Error al actualizar la Institución.");
                }
            }

            return View(institucion);
        }


        public async Task<IActionResult> Delete(int id)
        {
            // Llamada al API de Instituciones para eliminar
            var response = await _httpClient.DeleteAsync($"/api/Instituciones/eliminarInstitucion?id={id}");

            if (response.IsSuccessStatusCode)
            {
                // Maneja el caso de eliminación exitosa, redirigiendo al índice
                return RedirectToAction("Index");
            }
            else
            {
                // Maneja el caso de error en la solicitud DELETE
                TempData["Error"] = "Error al eliminar la institución.";
                return RedirectToAction("Index");
            }
        }








    }
}
