using MegmmentClasses.Core.Entities;
using MegmmentClasses.Core.Repositories;
using MegmmentClasses.Core.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MegmmentClasses.Service
{
    public class StudentService:IStudentService
    {
        private readonly IStudentRepository _studentRepository;
        public StudentService(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }
        public async Task<List<Student>> GetAllAsync()//
        { return await _studentRepository.GetAllAsync(); }
        public async Task<Student> GetByIdAsync(string id)
        { return await _studentRepository.GetByIdAsync(id); }
        public async Task<Student> GetByNameAsync(string name)
        { return await _studentRepository.GetByNameAsync(name); }
        public async Task<Student> DeleteAsync(string id)
        { 
            var s = await _studentRepository.DeleteAsync(id);
            await _studentRepository.SaveAsync();
            return s;
        }
        public async Task<Student> UpdateAsync(Student student)
        { 
            var s = await _studentRepository.UpdateAsync(student);
            await _studentRepository.SaveAsync();
            return s;
        }
        public async Task<Student> AddAsync(Student student)
        { 
            var s = await _studentRepository.AddAsync(student);
            await _studentRepository.SaveAsync();
            return s;
        }
    }
}
