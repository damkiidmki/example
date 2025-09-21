using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Example.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PermissionsController : ControllerBase
{
    [HttpGet]
    
    [Authorize]
    public IEnumerable<string> Get()
    {
        var user = User;
        return new string[] { "value1", "value2" };
    }
}
