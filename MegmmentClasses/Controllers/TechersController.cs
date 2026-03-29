using Microsoft.AspNetCore.Mvc;
using MegmmentClasses.Core.Services;
using MegmmentClasses.Core.Entities;
using AutoMapper;
using MegmmentClasses.Core.DTOs;
using MegmmentClasses.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace MegmmentClasses.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // חובה להיות מחובר
    public class TeachersController : ControllerBase
    {
        private readonly ITeacherService _teacherService;
        private readonly IMapper _mapper;

        public TeachersController(ITeacherService teacherService, IMapper mapper)
        {
            _teacherService = teacherService;
            _mapper = mapper;
        }

        // GET: api/Teachers
        [HttpGet]
        public async Task<ActionResult<List<TeacherDTO>>> Get()
        {
            // כולם יכולים לראות את רשימת המורים
            var teachers = await _teacherService.GetAllAsync();
            var teacherDtos = _mapper.Map<List<TeacherDTO>>(teachers);
            return Ok(teacherDtos);
        }

        // GET api/Teachers/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TeacherDTO>> Get(string id)
        {
            var teacher = await _teacherService.GetByIdAsync(id);
            if (teacher == null) return NotFound();

            // לוגיקה: מורה יכול לראות רק את עצמו (אלא אם הוא אדמין)
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var currentUserRole = User.FindFirst(ClaimTypes.Role)?.Value;

            if (currentUserRole == "Teacher" && currentUserId != id)
            {
                return Forbid();
            }

            var teacherDto = _mapper.Map<TeacherDTO>(teacher);
            return Ok(teacherDto);
        }

        // POST api/Teachers
        [HttpPost]
        [Authorize(Roles = "Admin")] // רק מנהל מוסיף מורים חדשים
        public async Task<ActionResult> Post([FromBody] TeacherPModel model)
        {
            var existingTeacher = await _teacherService.GetByIdAsync(model.Id);
            if (existingTeacher != null) return Conflict("המורה כבר קיים");

            var teacherEntity = _mapper.Map<Teacher>(model);
            var createdTeacher = await _teacherService.AddAsync(teacherEntity);

            return Ok(_mapper.Map<TeacherDTO>(createdTeacher));
        }

        // PUT api/Teachers/5
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(string id, [FromBody] TeacherPModel model)
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var currentUserRole = User.FindFirst(ClaimTypes.Role)?.Value;

            // מורה יכול לערוך רק את עצמו. מנהל יכול הכל.
            if (currentUserRole == "Teacher" && currentUserId != id)
            {
                return Forbid();
            }

            var existingTeacher = await _teacherService.GetByIdAsync(id);
            if (existingTeacher == null) return NotFound();

            var teacherToUpdate = _mapper.Map<Teacher>(model);
            teacherToUpdate.Id = id;

            var updatedTeacher = await _teacherService.UpdateAsync(teacherToUpdate);
            return Ok(_mapper.Map<TeacherDTO>(updatedTeacher));
        }

        // DELETE api/Teachers/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")] // רק מנהל מוחק מורים
        public async Task<ActionResult> Delete(string id)
        {
            var result = await _teacherService.DeleteAsync(id);
            if (result == null) return NotFound();
            return NoContent();
        }
    }
}