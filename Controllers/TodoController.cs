using Microsoft.AspNetCore.Mvc;
using System.Linq;
using TodoAPI.Models;
using TodoAPI.Models.DTOs;
using TodoAPI.Interfaces;

namespace TodoAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoController : ControllerBase
    {
        private readonly ITodoService _service;

        public TodoController(ITodoService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(new { data = _service.GetAll() });

        [HttpPost]
        public IActionResult Add(TodoItem item) => CreatedAtAction(nameof(GetAll), new { id = item.Id }, _service.Add(item));
    }

    // [ApiController]
    // [Route("api/[controller]")]
    // public class UserController : ControllerBase
    // {
    //     private readonly IUserService _userService;
    //     public UserController(IUserService userService)
    //     {
    //         _userService = userService;
    //     }

    //     [HttpGet]
    //     public IActionResult GetAll() => Ok(new { data = _userService.GetAllUsers() });

    //     [HttpPost]
    //     public IActionResult Add(UserItem user) => CreatedAtAction(nameof(GetAll), new { id = user.Id }, _userService.AddUser(user));
    // }

    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        // [HttpGet]
        // public IActionResult GetAll() => Ok(new { data = _userService.GetAllUsers() });
        [HttpGet]
        public IActionResult GetAll()
        {
            var users = _userService.GetAllUsers();
            var response = users.Select(user => new CreateUserResponseDTO
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email
            });
            return Ok(new { data = response });
        }

        [HttpPost]
        public IActionResult Add([FromBody] CreateUserRequestDTO userReqDTO)
        {
            var user = new UserItem
            {
                Name = userReqDTO.Name,
                Email = userReqDTO.Email
            };
            var result = _userService.AddUser(user);
            var response = new CreateUserResponseDTO
            {
                Id = result.Id,
                Name = result.Name,
                Email = result.Email
            };
            return CreatedAtAction(nameof(GetAll), new { id = response.Id }, response);
        }
    }

}
