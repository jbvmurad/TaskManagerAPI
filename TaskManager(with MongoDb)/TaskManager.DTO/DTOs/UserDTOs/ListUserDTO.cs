using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManager.DTO.DTOs.TaskDTO;


namespace TaskManager.DTO.DTOs.UserDTO
{
    public class ListUserDTO
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public List<ListTaskDTO> Tasks { get; set; } = new();
    }
}
