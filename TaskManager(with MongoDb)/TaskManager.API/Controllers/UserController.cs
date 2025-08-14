using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Business.Services.Abstract;
using TaskManager.DTO.DTOs.UserDTO;
using TaskManager.Entity.Entities;

namespace TaskManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserController(IGeneric<User> _userservice , IMapper mapper) : ControllerBase
    {
        [HttpGet]
        public IActionResult GetList()
        {
            var users =_userservice.GetList();
            if (users == null)
            {
                return NotFound("No users found.");
            }
            return Ok(users);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var existinguser = _userservice.GetById(id);
            if (existinguser == null)
            {
                return NotFound("User  not found.");
            }
            return Ok(existinguser);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var existinguser = _userservice.GetById(id);
            if (existinguser == null)
            {
                return NotFound("User not found.");
            }
            _userservice.Delete(id);
            return Ok("User deleted successfully.");
        }

        [HttpPost]
        public IActionResult Create(CreateUserDTO createUserDTO)
        {
            var newUser = mapper.Map<User>(createUserDTO);
            _userservice.Add(newUser);
            return Ok("User created successfully");
        }
        [HttpPut]
        public IActionResult Update(UpdateUserDTO updateUserDTO)
        {
            var updatedUser = mapper.Map<User>(updateUserDTO);
            _userservice.Update(updatedUser);
            return Ok("User updated successfully");
        }
    }
}
