using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManager.DTO.DTOs.UserDTO;

namespace TaskManager.DTO.DTOs.TaskDTO
{
    public class ListTaskDTO
    {
        public int TaskId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? DueDate { get; set; }

        public bool IsCompleted { get; set; }
        public int UserId { get; set; }
        public ListUserDTO User { get; set; }
    }
}
