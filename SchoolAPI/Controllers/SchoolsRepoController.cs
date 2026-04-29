using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SchoolAPI.DTOs;
using SchoolAPI.Models;
using SchoolAPI.Repositories;

namespace SchoolAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SchoolsRepoController : ControllerBase
    {
        private readonly IUniversityRepository _repo;
        private readonly IMapper _mapper;

        public SchoolsRepoController(IUniversityRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        // GET: api/SchoolsRepo/get-all-schools
        [HttpGet("get-all-schools")]
        public ActionResult<IEnumerable<School>> GetSchools()
        {
            return Ok(_repo.GetSchools());
        }

        // GET: api/SchoolsRepo/get-school-by-id/{id}
        [HttpGet("get-school-by-id/{id}")]
        public ActionResult<School> GetSchool(int id)
        {
            var school = _repo.GetSchoolById(id);
            if (school == null)
                return NotFound();
            return Ok(school);
        }

        // GET: api/SchoolsRepo/search-by-name?name=xxx
        [HttpGet("search-by-name")]
        public ActionResult<IEnumerable<School>> SearchByName(string name)
        {
            return Ok(_repo.GetSchoolsByName(name));
        }

        // POST: api/SchoolsRepo/create-school
        [HttpPost("create-school")]
        public ActionResult PostSchool(School school)
        {
            _repo.AddSchool(school);
            return Ok();
        }

        // PUT: api/SchoolsRepo/edit-school/{id}
        [HttpPut("edit-school/{id}")]
        public ActionResult PutSchool(int id, School school)
        {
            if (id != school.Id)
                return BadRequest();
            _repo.UpdateSchool(school);
            return NoContent();
        }

        // DELETE: api/SchoolsRepo/delete-school/{id}
        [HttpDelete("delete-school/{id}")]
        public ActionResult DeleteSchool(int id)
        {
            _repo.DeleteSchool(id);
            return NoContent();
        }

        // ---- Actions DTO ----

        // GET: api/SchoolsRepo/list-schools
        [HttpGet("list-schools")]
        public ActionResult<IEnumerable<SchoolDto>> ListSchools()
        {
            return Ok(_repo.GetSchools().Select(s => _mapper.Map<SchoolDto>(s)));
        }

        // POST: api/SchoolsRepo/add-new-school
        [HttpPost("add-new-school")]
        public ActionResult AddSchool(SchoolDto newschool)
        {
            var school = _mapper.Map<School>(newschool);
            _repo.AddSchool(school);
            return Ok();
        }
    }
}
