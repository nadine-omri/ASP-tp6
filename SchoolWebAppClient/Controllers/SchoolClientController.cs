using Microsoft.AspNetCore.Mvc;
using SchoolWebAppClient.Models;
using System.Text;
using System.Text.Json;

namespace SchoolWebAppClient.Controllers
{
    public class SchoolClientController : Controller
    {
        private readonly HttpClient _client;

        // Version avec injection HttpClient
        public SchoolClientController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("SchoolAPI");
        }

        // GET: SchoolClient/GetAllSchools
        public async Task<IActionResult> GetAllSchools()
        {
            HttpResponseMessage response = await _client
                .GetAsync("api/SchoolsRepo/get-all-schools");

            if (response.IsSuccessStatusCode)
            {
                var schools = await response.Content
                    .ReadFromJsonAsync<IEnumerable<SchoolClient>>();
                return View(schools);
            }
            return View();
        }

        // GET: SchoolClient/GetSchoolById/5
        public async Task<IActionResult> GetSchoolById(int id)
        {
            HttpResponseMessage response = await _client
                .GetAsync($"api/SchoolsRepo/get-school-by-id/{id}");

            if (response.IsSuccessStatusCode)
            {
                var school = await response.Content.ReadFromJsonAsync<SchoolClient>();
                return View(school);
            }
            return NotFound();
        }

        // GET: SchoolClient/GetSchoolByName?name=xxx
        public async Task<IActionResult> GetSchoolByName(string name)
        {
            HttpResponseMessage response = await _client
                .GetAsync($"api/SchoolsRepo/search-by-name?name={name}");

            if (response.IsSuccessStatusCode)
            {
                var schools = await response.Content
                    .ReadFromJsonAsync<IEnumerable<SchoolClient>>();
                return View(schools);
            }
            return View();
        }

        // GET: SchoolClient/CreateSchool
        [HttpGet]
        public IActionResult CreateSchool()
        {
            return View();
        }

        // POST: SchoolClient/CreateSchool
        [HttpPost]
        public async Task<IActionResult> CreateSchool(SchoolClient school)
        {
            HttpResponseMessage response = await _client
                .PostAsJsonAsync("api/SchoolsRepo/create-school", school);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(GetAllSchools));

            return View();
        }

        // GET: SchoolClient/EditSchool/5
        [HttpGet]
        public async Task<IActionResult> EditSchool(int id)
        {
            HttpResponseMessage response = await _client
                .GetAsync($"api/SchoolsRepo/get-school-by-id/{id}");

            if (response.IsSuccessStatusCode)
            {
                var school = await response.Content.ReadFromJsonAsync<SchoolClient>();
                return View(school);
            }
            return NotFound();
        }

        // POST: SchoolClient/EditSchool
        [HttpPost]
        public async Task<IActionResult> EditSchool(SchoolClient school)
        {
            HttpResponseMessage response = await _client
                .PutAsJsonAsync($"api/SchoolsRepo/edit-school/{school.Id}", school);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(GetAllSchools));

            return View();
        }

        // GET: SchoolClient/DeleteSchool/5
        [HttpGet]
        public async Task<IActionResult> DeleteSchool(int id)
        {
            HttpResponseMessage response = await _client
                .GetAsync($"api/SchoolsRepo/get-school-by-id/{id}");

            if (response.IsSuccessStatusCode)
            {
                var school = await response.Content.ReadFromJsonAsync<SchoolClient>();
                return View(school);
            }
            return NotFound();
        }

        // POST: SchoolClient/DeleteSchool
        [HttpPost]
        public async Task<IActionResult> DeleteSchool(SchoolClient school)
        {
            HttpResponseMessage response = await _client
                .DeleteAsync($"api/SchoolsRepo/delete-school/{school.Id}");

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(GetAllSchools));

            return View();
        }
    }
}
