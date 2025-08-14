using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Business.Services.Abstract;
using TaskManager.DTO.DTOs.TaskDTO;
using TaskManager.DTO.DTOs.UserDTO;
using TaskManager.Entity.Entities;

namespace TaskManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TaskController(IGeneric <Tasks> _taskservice , IMapper mapper) : ControllerBase
    {
        [HttpGet]
        public IActionResult GetList()
        {
            var tasks = _taskservice.GetList();
            if (tasks == null)
            {
                return NotFound("No tasks found.");
            }
            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var existingtask = _taskservice.GetById(id);
            if (existingtask == null)
            {
                return NotFound("Task  not found.");
            }
            return Ok(existingtask);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var existingtask = _taskservice.GetById(id);
            if (existingtask == null)
            {
                return NotFound("Task  not found.");
            }
            _taskservice.Delete(id);
            return Ok("Task deleted successfully.");
        }

        [HttpPost]
        public IActionResult Create(CreateTaskDTO createTaskDTO)
        {
            var newTask = mapper.Map<Tasks>(createTaskDTO);
            _taskservice.Add(newTask);
            return Ok("Task created successfully");
        }
        [HttpPut]
        public IActionResult Update(UpdateTaskDTO updateTaskDTO)
        {
            var updatedTask = mapper.Map<Tasks>(updateTaskDTO);
            _taskservice.Update(updatedTask);
            return Ok("Task updated successfully");
        }
    }
}
