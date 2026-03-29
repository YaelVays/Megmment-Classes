using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using MegmmentClasses.Core.Entities;
using MegmmentClasses.Core.Repositories;
using MegmmentClasses.Core.Services;
using Microsoft.Extensions.Configuration; // עבור IConfiguration
using Microsoft.IdentityModel.Tokens;     // עבור SymmetricSecurityKey, SecurityAlgorithms, SigningCredentials
using System.IdentityModel.Tokens.Jwt;    // עבור JwtSecurityToken, JwtSecurityTokenHandler

namespace MegmmentClasses.Service
{
    public class AuthService : IAuthService
    {
        private readonly IStudentRepository _studentRepository;
        private readonly ITeacherRepository _teacherRepository; // להוסיף את זה
        private readonly IConfiguration _configuration;

        public AuthService(IStudentRepository studentRepository,
                           ITeacherRepository teacherRepository,
                           IConfiguration configuration)
        {
            _studentRepository = studentRepository;
            _teacherRepository = teacherRepository;
            _configuration = configuration;
        }

        private string GenerateJwtToken(string userId, string role, string displayName)
        {
            // 1. הגדרת ה-Claims (המידע שנשמר בתוך הטוקן)
            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, userId), // ה-ID של המשתמש
        new Claim(ClaimTypes.Name, displayName),      // השם לתצוגה
        new Claim(ClaimTypes.Role, role)               // התפקיד: Admin, Teacher או Student
    };

            // 2. שליפת המפתח הסודי מה-appsettings.json
            var keyString = _configuration["JWT:Key"];
            if (string.IsNullOrEmpty(keyString)) throw new Exception("JWT Key is missing in configuration");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // 3. יצירת הטוקן
            var tokenDescriptor = new JwtSecurityToken(
                issuer: _configuration["JWT:Issuer"],
                audience: _configuration["JWT:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(3), // תוקף ל-3 שעות
                signingCredentials: creds
            );

            // 4. המרת אובייקט הטוקן למחרוזת (String)
            return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
        }
        public async Task<string?> LoginAsync(LoginModel loginModel)
        {
            string role = "";
            string userId = "";
            string displayName = "";

            // 1. בדיקת מנהל (ADMIN)
            if (loginModel.UserName == "ADMIN" && loginModel.Password == "admin")
            {
                role = "Admin";
                userId = "0";
                displayName = "מנהל מערכת";
            }
            else
            {
                // 2. בדיקה האם זה מורה
                var teacher = await _teacherRepository.GetByIdAsync(loginModel.UserName);
                // כאן תוסיף בדיקת סיסמה אם יש לך בשדה הטלפון או שדה ייעודי
                if (teacher != null && teacher.Phone == loginModel.Password)
                {
                    role = "Teacher";
                    userId = teacher.Id;
                    displayName = teacher.Name;
                }
                else
                {
                    // 3. בדיקה האם זה סטודנט
                    var student = await _studentRepository.GetByIdAsync(loginModel.UserName);
                    if (student != null && student.Phone == loginModel.Password)
                    {
                        role = "Student";
                        userId = student.Id;
                        displayName = student.Name;
                    }
                }
            }

            if (string.IsNullOrEmpty(role)) return null;

            return GenerateJwtToken(userId, role, displayName);
        }
    }
}
