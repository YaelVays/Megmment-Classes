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
    [Authorize] // כולם חייבים להיות מחוברים
    public class CourseController : ControllerBase
    {
        private readonly ICourseService _courseService;
        private readonly IMapper _mapper;

        public CourseController(ICourseService courseService, IMapper mapper)
        {
            _courseService = courseService;
            _mapper = mapper;
        }

        // --- פונקציות צפייה (פתוח לכולם) ---

        [HttpGet]
        public async Task<ActionResult<List<CourseDTO>>> Get()
        {
            var courses = await _courseService.GetAllAsync();
            var courseDtos = _mapper.Map<List<CourseDTO>>(courses);
            return Ok(courseDtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CourseDTO>> Get(int id)
        {
            var course = await _courseService.GetByCodeAsync(id);
            if (course == null) return NotFound();

            return Ok(_mapper.Map<CourseDTO>(course));
        }

        // --- פונקציות ניהול (מנהל בלבד) ---

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> Post([FromBody] CoursePModel model)
        {
            var existingCourse = await _courseService.GetByCodeAsync(model.Id);
            if (existingCourse != null) return Conflict("הקורס כבר קיים");

            var courseEntity = _mapper.Map<Course>(model);
            var createdCourse = await _courseService.AddAsync(courseEntity);

            return Ok(_mapper.Map<CourseDTO>(createdCourse));
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> Put(int id, [FromBody] CoursePModel model)
        {
            var existingCourse = await _courseService.GetByCodeAsync(id);
            if (existingCourse == null) return NotFound();

            var courseToUpdate = _mapper.Map<Course>(model);
            courseToUpdate.Id = id;

            await _courseService.UpdateAsync(courseToUpdate);
            return Ok("הקורס עודכן בהצלחה");
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _courseService.DeleteAsync(id);
            if (result == null) return NotFound();
            return NoContent();
        }

        // --- פונקציות רישום (תלמידים) ---

        //[HttpPost("{courseId}/enroll")]
        //[Authorize(Roles = "Student")]
        //public async Task<ActionResult> Enroll(int courseId)
        //{
        //    // שליפת ה-ID של הסטודנט מהטוקן
        //    var studentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        //    if (string.IsNullOrEmpty(studentId)) return Unauthorized();

        //    // כאן קוראים לשירות הרישום (וודא שיש לך פונקציה כזו ב-Service)
        //    // await _courseService.EnrollStudentAsync(courseId, studentId);

        //    return Ok("נרשמת לקורס בהצלחה");
        //}

        //[HttpDelete("{courseId}/unenroll")]
        //[Authorize(Roles = "Student")]
        //public async Task<ActionResult> Unenroll(int courseId)
        //{
        //    var studentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        //    if (string.IsNullOrEmpty(studentId)) return Unauthorized();

        //    // ביטול רישום
        //    // await _courseService.UnenrollStudentAsync(courseId, studentId);

        //    return Ok("הרישום לקורס בוטל");
        //}
    }
}