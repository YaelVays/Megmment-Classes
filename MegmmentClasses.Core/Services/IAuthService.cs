using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MegmmentClasses.Core.Entities;

namespace MegmmentClasses.Core.Services
{
    public interface IAuthService
    {
        // הפונקציה מחזירה מחרוזת (הטוקן) או null אם הפרטים שגויים
        Task<string?> LoginAsync(LoginModel loginModel);
    }
}
