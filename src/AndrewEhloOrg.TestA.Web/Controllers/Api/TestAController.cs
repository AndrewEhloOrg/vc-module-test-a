using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Permissions = AndrewEhloOrg.TestA.Core.ModuleConstants.Security.Permissions;

namespace AndrewEhloOrg.TestA.Web.Controllers.Api;

[Authorize]
[Route("api/test-a")]
public class TestAController : Controller
{
    // GET: api/test-a
    /// <summary>
    /// Get message
    /// </summary>
    /// <remarks>Return "Hello world!" message</remarks>
    [HttpGet]
    [Route("")]
    [Authorize(Permissions.Read)]
    public ActionResult<string> Get()
    {
        return Ok(new { result = "Hello world!" });
    }
}
