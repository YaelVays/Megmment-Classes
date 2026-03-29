using MegmmentClasses.Core.Entities;
using MegmmentClasses.Core.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace MegmmentClasses.Data.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly DataContext _context;
        public StudentRepository(DataContext context)
        {
            _context = context;
        }

        public async Task<List<Student>> GetAllAsync()
        {
            return await _context.student.ToListAsync();
        }

        public async Task<Student> GetByIdAsync(string Id)
        {
            return await _context.student.FirstOrDefaultAsync(s => s.Id == Id);
        }

        public async Task<Student> GetByNameAsync(string Name)
        {
            return await _context.student.FirstOrDefaultAsync(s => s.Name == Name);
        }

        public async Task<Student> DeleteAsync(string id)
        {
            var s = await GetByIdAsync(id);
            _context.student.Remove(s); // Remove is not async
            return s;
        }

        public async Task<Student> UpdateAsync(Student student)
        {
            var s = await GetByIdAsync(student.Id);
            s.Name = student.Name;
            s.Phone = student.Phone;
            s.Grade = student.Grade;
            s.Courses = student.Courses;
            return s;
        }

        public async Task<Student> AddAsync(Student student)
        {
            var result = await _context.student.AddAsync(student);
            return result.Entity; 
        }

        public async Task<AppUser?> GetUserByCredentialsAsync(string userName, string password)
        {
            return await _context.Users
                .Include(u => u.Student) // טעינת הסטודנט המקושר
                .FirstOrDefaultAsync(u => u.UserName == userName && u.Password == password);
        }

        /// <summary>
        /// פונקציה לסנכרון ראשוני: יוצרת משתמש לכל סטודנט שאין לו עדיין גישה
        /// </summary>
        public async Task<int> SyncStudentsToUsersAsync()
        {
            // מוצא סטודנטים שאינם קיימים בטבלת המשתמשים
            var studentsWithoutAccount = await _context.student
                .Where(s => !_context.Users.Any(u => u.StudentId == s.Id))
                .ToListAsync();

            if (!studentsWithoutAccount.Any()) return 0;

            var newUsers = studentsWithoutAccount.Select(s => new AppUser
            {
                StudentId = s.Id,
                UserName = s.Id,    // ברירת מחדל: ת"ז
                Password = s.Phone  // ברירת מחדל: טלפון
            }).ToList();

            await _context.Users.AddRangeAsync(newUsers);
            await _context.SaveChangesAsync();

            return newUsers.Count;
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}