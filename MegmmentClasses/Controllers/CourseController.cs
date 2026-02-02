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
    public class CourseController : ControllerBase
    {
        private readonly ICourseService _courseService;
        private readonly IMapper _mapper;

        public CourseController(ICourseService courseService, IMapper mapper)
        {
            _courseService = courseService;
            _mapper = mapper;
        }

        // GET: api/Course
        [HttpGet]
        public async Task<List<CourseDTO>> Get()
        {
            // הוספת await במקום .Result
            var courses = await _courseService.GetAllAsync();
            var courseDtos = _mapper.Map<List<CourseDTO>>(courses);

            return courseDtos;
        }

        // GET api/Course/5
        [HttpGet("{id}")]
        public async Task<ActionResult> Get(int id)
        {
            // הוספת await
            var course = await _courseService.GetByCodeAsync(id);

            if (course == null)
            {
                return NotFound();
            }

            var courseDto = _mapper.Map<CourseDTO>(course);
            return Ok(courseDto);
        }

        // POST api/Course
        [HttpPost]
        public async Task<ActionResult> Post([FromBody] CoursePModel model)
        {
            // בדיקה אם הקורס כבר קיים
            var existingCourse = await _courseService.GetByCodeAsync(model.Id);
            if (existingCourse != null)
            {
                return Conflict("Course already exists");
            }

            // יצירת ישות חדשה מהמודל
            var courseEntity = new Course
            {
                NameCourse = model.NameCourse,
                TeacherId = model.TeacherId,
                GradeStart = model.GradeStart,
                GradeEnd = model.GradeEnd,
                Days = model.Days,
                Time = model.Time
            };

            var createdCourse = await _courseService.AddAsync(courseEntity);
            return Ok(createdCourse);
        }

        // PUT api/Course/5
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] CoursePModel model)
        {
            var existingCourse = await _courseService.GetByCodeAsync(id);
            if (existingCourse == null)
            {
                return NotFound();
            }

            var courseToUpdate = new Course
            {
                Id = id,
                NameCourse = model.NameCourse,
                TeacherId = model.TeacherId,
                GradeStart = model.GradeStart,
                GradeEnd = model.GradeEnd,
                Days = model.Days,
                Time = model.Time
            };

            var updatedCourse = await _courseService.UpdateAsync(courseToUpdate);
            return Ok(updatedCourse);
        }

        // DELETE api/Course/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var c = await _courseService.DeleteAsync(id);
            if (c == null)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}