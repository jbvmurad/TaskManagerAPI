using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManager.Business.Services.Abstract
{
    public interface IJwtSettings
    {
        string GenerateToken(string username);
        string GetUsernameFromToken(string token);
        bool ValidateToken(string token);
        bool ValidateCredentials(string username, string password);
    }
}
