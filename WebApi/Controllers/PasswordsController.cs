using Microsoft.AspNetCore.Mvc;
using Services;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PasswordsController : ControllerBase
    {
        IPasswordsService passwordService;
        IConfiguration configuration;
        public PasswordsController(IPasswordsService passwordService, IConfiguration configuration)
        {
            this.passwordService = passwordService;
            this.configuration = configuration;
        }

        // POST api/<PasswordController>
        [HttpPost]
        public ActionResult<int> Post([FromBody] string password)
        {
            return passwordService.Post(password);        
        }
    }
}
