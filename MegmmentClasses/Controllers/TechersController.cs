using Microsoft.AspNetCore.Mvc;
using MegmmentClasses.Core.Services;
using MegmmentClasses.Core.Entities;
using AutoMapper;
using MegmmentClasses.Core.DTOs;
using MegmmentClasses.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MegmmentClasses.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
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
        public async Task<List<TeacherDTO>> Get()//await
        {
            var teachers = _teacherService.GetAllAsync();
            var teacherDtos = _mapper.Map<List<TeacherDTO>>(teachers.Result);

            return teacherDtos;
        }

        // GET api/Teachers/5
        [HttpGet("{id}")]
        public async Task<ActionResult> Get(string id)
        {
            var teacher = await _teacherService.GetByIdAsync(id);

            if (teacher == null)
            {
                return NotFound();
            }

            var teacherDto = _mapper.Map<TeacherDTO>(teacher);
            return Ok(teacherDto);
        }

        // POST api/Teachers
        [HttpPost]
        public async Task<ActionResult> Post([FromBody] TeacherPModel model)
        {
            var existingTeacher = await _teacherService.GetByIdAsync(model.Id);
            if (existingTeacher != null)
            {
                return Conflict("Teacher already exists");
            }

            var teacherEntity = new Teacher
            {
                Id = model.Id,
                Name = model.Name,
                Phone = model.Phone
            };

            var createdTeacher = await _teacherService.AddAsync(teacherEntity);
            return Ok(createdTeacher);
        }

        // PUT api/Teachers/5
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(string id, [FromBody] TeacherPModel model)
        {
            var existingTeacher = await _teacherService.GetByIdAsync(id);
            if (existingTeacher == null)
            {
                return NotFound();
            }

            var teacherToUpdate = new Teacher
            {
                Id = id,
                Name = model.Name,
                Phone = model.Phone
            };

            var updatedTeacher = await _teacherService.UpdateAsync(teacherToUpdate);
            return Ok(updatedTeacher);
        }

        // DELETE api/Teachers/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            var t = await _teacherService.DeleteAsync(id);
            if (t == null)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}