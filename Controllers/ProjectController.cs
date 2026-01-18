using DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Service;

namespace OnionArchitecture.Controllers
{
    //here we can achieve abstraction by exposing only the necessary endpoints to the client
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectController : ControllerBase
    {
        private readonly IProjectService _projectService;

        public ProjectController(IProjectService projectService)
        {
            _projectService = projectService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var projects = await _projectService.GetAll();
            return Ok(projects);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var project = await _projectService.GetById(id);
            if (project == null)
            {
                return NotFound();
            }
            return Ok(project);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProjectCreateDto projectCreateDto)
        {
            await _projectService.Add(projectCreateDto);
            return Ok("Project created successfully");
        }
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] ProjectUpdateDto projectUpdateDto)
        {
            await _projectService.Update(projectUpdateDto);
            return Ok("Project updated successfully");
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _projectService.Delete(id);
            return Ok("Project deleted successfully");
        }
    }
}
