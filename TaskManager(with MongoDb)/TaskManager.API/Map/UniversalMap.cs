using AutoMapper;
using TaskManager.DTO.DTOs.TaskDTO;
using TaskManager.DTO.DTOs.UserDTO;
using TaskManager.Entity.Entities;

namespace TaskManager.API.Map
{
    public class UniversalMap :Profile
    {
        public UniversalMap()
        {
            ConfigureUserMap();
            ConfigureTaskMap();
        }
        private void ConfigureUserMap()
        {
            CreateMap<User, ListUserDTO>().ReverseMap();
            CreateMap<User, CreateUserDTO>().ReverseMap();
            CreateMap<User, UpdateUserDTO>().ReverseMap();

        }

        private void ConfigureTaskMap() 
        {
            CreateMap<Tasks, ListTaskDTO>().ReverseMap();
            CreateMap<Tasks, CreateTaskDTO>().ReverseMap();
            CreateMap<Tasks, UpdateTaskDTO>().ReverseMap();
        }
    }
}
