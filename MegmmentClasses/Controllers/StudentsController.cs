using AutoMapper;
using MegmmentClasses.Core.DTOs;
using MegmmentClasses.Core.Entities;
using MegmmentClasses.Core.Services;
using MegmmentClasses.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MegmmentClasses.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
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
        public async Task<ActionResult<StudentDTO>> Get()
        {
            var sList = await _studentService.GetAllAsync();
            var sDTOList = _mapper.Map<List<StudentDTO>>(sList); // המרה מסטודנט ל-DTO
            return Ok(sDTOList);
        }

        // GET api/Students/5
        [HttpGet("{id}")]
        public async Task<ActionResult> Get(string id)
        {
            var student = await _studentService.GetByIdAsync(id);
            if (student == null)
                return NotFound();

            var sDto = _mapper.Map<StudentDTO>(student);
            return Ok(sDto);
        }

        // POST api/Students
        [HttpPost]
        public async Task<ActionResult> Post([FromBody] StudentPModel model)
        {
            var existingStu = await _studentService.GetByIdAsync(model.Id);
            if (existingStu != null)
                return Conflict("Student already exists");

            // יצירת אובייקט Student באופן ידני
            var studentEntity = new Student
            {
                Id = model.Id,
                Name = model.Name,
                Grade = model.Grade,
                Phone = model.Phone
            };

            var result = await _studentService.AddAsync(studentEntity); // הוספת הסטודנט לשירות
            var studentDto = _mapper.Map<StudentDTO>(result); // המרה ל-DTO
            return Ok(studentDto); // החזרת ה-DTO
        }

        // PUT api/Students/5
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(string id, [FromBody] StudentPModel model)
        {
            var existingStu = await _studentService.GetByIdAsync(id);
            if (existingStu == null)
                return NotFound();

            // יצירת אובייקט Student באופן ידני
            var studentToUpdate = new Student
            {
                Id = id,
                Name = model.Name,
                Grade = model.Grade,
                Phone = model.Phone
            };

            var result = await _studentService.UpdateAsync(studentToUpdate); // עדכון הסטודנט בשירות
            var studentDto = _mapper.Map<StudentDTO>(result); // המרה ל-DTO
            return Ok(studentDto); // החזרת ה-DTO
        }

        // DELETE api/Students/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            var existingStu = await _studentService.GetByIdAsync(id);
            if (existingStu == null)
                return NotFound();

            await _studentService.DeleteAsync(id); // מחיקת הסטודנט
            return NoContent(); // החזרת תשובה ריקה
        }
    }
}
