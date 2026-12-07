using Microsoft.AspNetCore.Mvc;
using Services;
using System.Text.Json;
using Entities;
using DTOs;
using AutoMapper;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class UsersController : ControllerBase
    {
        private readonly IUsersService userService;
        private readonly IConfiguration configuration;
        private readonly ILogger<UsersController> logger;
        private readonly IMapper mapper;
        private readonly IPasswordsService passwordsService;

        public UsersController(IUsersService userService, IConfiguration configuration, ILogger<UsersController> logger, IMapper mapper, IPasswordsService passwordsService)
        {
            this.userService = userService;
            this.configuration = configuration;
            this.logger = logger;
            this.passwordsService = passwordsService;
            this.mapper = mapper;
        }

        // GET api/<UsersController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ToUserDTO>> Get(int id)
        {
            User user = await userService.GetById(id);
            if (user != null)
            {
                return mapper.Map<ToUserDTO>(user);
            }
            return NoContent();
            
        }
        
        // POST api/<UsersController>
        [HttpPost]
        public async Task<ActionResult<ToUserDTO>> Post([FromBody] FromUserDTO userDto)
        {
            int passwordStrength = (passwordsService.Post(userDto.Password));

            if (passwordStrength < int.Parse(configuration["passwordStrength"]))
            {
                return BadRequest("not a strong password");
            }
            try
            {
                User user = await userService.Post(mapper.Map<User>(userDto));
                return CreatedAtAction(nameof(Get), new { Id = user.Id }, mapper.Map<ToUserDTO>(user));
            }
            catch (EmailAlreadyExistsException ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpPost("login")]
        public async Task<ActionResult<ToUserDTO>> Login([FromBody] LoginUserDTO loginUserDTO)
        {
            User user = await userService.Login(mapper.Map<LoginUser>(loginUserDTO));
           if (user!= null)
           {
               logger.LogInformation($"user {user.Id} sucssesfuly log in");
               return Ok(mapper.Map<ToUserDTO>(user));
           } 
           return NoContent();
        }



        // PUT api/<UsersController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] FromUserDTO userToUpdateDto)
        {

            int passwordStrength = (passwordsService.Post(userToUpdateDto.Password));

            if (passwordStrength < int.Parse(configuration["passwordStrength"]))
            {
                return BadRequest("not a strong password");
            }
            try
            {
                User userToUpdate = mapper.Map<User>(userToUpdateDto);
                await userService.Put(id, userToUpdate);
                return Ok();
            }
            catch (EmailAlreadyExistsException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
