using Microsoft.AspNetCore.Mvc;


[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{

    [HttpPost("register")]
    public IActionResult UserRegistration(UserDTO userDto)
    {
        return Ok();
    }

    [HttpPost("login")]
    public IActionResult UserLogin(UserDTO userDto)
    {
        return Ok();
    }

    [HttpGet("{id}")]
    public IActionResult GetUserById(int id)
    {
        return Ok();
    }

    [HttpPut("{id}")]
    public IActionResult EditUser(int id)
    {
        return Ok();

    }

    [HttpDelete("{id}")]
    public IActionResult DeleteUser(int id)
    {
        return Ok();

    }

    [HttpGet("syncAPI")]
    public IActionResult SyncAPI()
    {
        Thread.Sleep(3000);
        return Ok();
    }
    
    [HttpGet("AsyncAPI")]
    public async Task<IActionResult> AsyncAPI()
    {
        await  Task.Delay(3000);
        return Ok();
    }
    
}
