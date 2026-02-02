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
    public class TeacherService : ITeacherService
    {
        private readonly ITeacherRepository _teacherRepository;
        public TeacherService(ITeacherRepository teacherRepository) 
        {
            _teacherRepository = teacherRepository;
        }
        public async Task<List<Teacher>> GetAllAsync()
        { return await _teacherRepository.GetAllAsync(); }
        public async Task<Teacher> GetByIdAsync(string id)
        { return await _teacherRepository.GetByIdAsync(id); }
        public async Task<Teacher> GetByNameAsync(string name)
        { return await _teacherRepository.GetByNameAsync(name); }
        public async Task<Teacher> DeleteAsync(string id)
        { 
            var t = await _teacherRepository.DeleteAsync(id);
            await _teacherRepository.SaveAsync();
            return t;
        }
        public async Task<Teacher> UpdateAsync(Teacher teacher)
        { 
            var t = await _teacherRepository.UpdateAsync(teacher);
            await _teacherRepository.SaveAsync();
            return t;
        }
        public async Task<Teacher> AddAsync(Teacher teacher)
        { 
            var t = await _teacherRepository.AddTeacherAsync(teacher);
            await _teacherRepository.SaveAsync();
            return t;
        }
    }
}
























//G6165548@@