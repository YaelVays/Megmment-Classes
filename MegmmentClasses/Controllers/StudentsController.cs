using AutoMapper;
using MegmmentClasses.Core.DTOs;
using MegmmentClasses.Core.Entities;
using MegmmentClasses.Core.Services;
using MegmmentClasses.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MegmmentClasses.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // חובה להיות מחובר לכל הפעולות
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;
        private readonly IMapper _mapper;

        public StudentsController(IStudentService studentService, IMapper mapper)
        {
            _studentService = studentService;
            _mapper = mapper;
        }

        // GET: api/Students
        [HttpGet]
        [Authorize(Roles = "Admin")] // רק מנהל יכול לראות רשימה של כולם
        public async Task<ActionResult<List<StudentDTO>>> Get()
        {
            var sList = await _studentService.GetAllAsync();
            var sDTOList = _mapper.Map<List<StudentDTO>>(sList);
            return Ok(sDTOList);
        }

        // GET api/Students/5
        [HttpGet("{id}")]
        public async Task<ActionResult> Get(string id)
        {
            // שליפת המידע מהטוקן
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var currentUserRole = User.FindFirst(ClaimTypes.Role)?.Value;

            // אם הוא תלמיד, הוא יכול לראות רק את ה-ID של עצמו
            if (currentUserRole == "Student" && currentUserId != id)
            {
                return Forbid(); // אין לך הרשאה לראות מישהו אחר
            }

            var student = await _studentService.GetByIdAsync(id);
            if (student == null)
                return NotFound();

            var sDto = _mapper.Map<StudentDTO>(student);
            return Ok(sDto);
        }

        // POST api/Students
        [HttpPost]
        [Authorize(Roles = "Admin")] // רק מנהל יכול להוסיף סטודנטים חדשים למערכת
        public async Task<ActionResult> Post([FromBody] StudentPModel model)
        {
            var existingStu = await _studentService.GetByIdAsync(model.Id);
            if (existingStu != null)
                return Conflict("הסטודנט כבר קיים במערכת");

            var studentEntity = _mapper.Map<Student>(model);
            var result = await _studentService.AddAsync(studentEntity);
            var studentDto = _mapper.Map<StudentDTO>(result);
            return Ok(studentDto);
        }

        // PUT api/Students/5
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(string id, [FromBody] StudentPModel model)
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var currentUserRole = User.FindFirst(ClaimTypes.Role)?.Value;

            // הגנה: תלמיד יכול לערוך רק את עצמו. מנהל יכול לערוך כל אחד.
            if (currentUserRole == "Student" && currentUserId != id)
            {
                return Forbid();
            }

            var existingStu = await _studentService.GetByIdAsync(id);
            if (existingStu == null)
                return NotFound();

            var studentToUpdate = _mapper.Map<Student>(model);
            studentToUpdate.Id = id; // וודוא שה-ID נשמר

            var result = await _studentService.UpdateAsync(studentToUpdate);
            var studentDto = _mapper.Map<StudentDTO>(result);
            return Ok(studentDto);
        }

        // DELETE api/Students/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")] // רק מנהל יכול למחוק סטודנט מהמערכת
        public async Task<ActionResult> Delete(string id)
        {
            var existingStu = await _studentService.GetByIdAsync(id);
            if (existingStu == null)
                return NotFound();

            await _studentService.DeleteAsync(id);
            return NoContent();
        }
    }
}