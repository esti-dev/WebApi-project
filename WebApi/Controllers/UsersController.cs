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
        //PasswordsController passwordsController;
        private IUsersService userService;
        IConfiguration configuration;
        ILogger<UsersController> logger;
        IMapper mapper;
        static IPasswordsService passwordsService;
        public UsersController(IUsersService userService, IConfiguration configuration, ILogger<UsersController> logger, IMapper mapper)
        {
            this.userService = userService;
            this.configuration = configuration;
            this.logger = logger;
            passwordsService = new PasswordsService();
            this.mapper = mapper;
            //this.passwordsController = new PasswordsController(passwordsService, configuration);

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
            catch (Exception ex)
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
            User userToUpdate = mapper.Map<User>(userToUpdateDto);
            await userService.Put(id, userToUpdate);
            return Ok();
        }
    }
}
