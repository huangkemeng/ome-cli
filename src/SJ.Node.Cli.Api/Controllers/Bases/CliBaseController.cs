using Microsoft.AspNetCore.Authorization;
using SJ.Node.Cli.Api.Engines.SwaggerEngines;
using Microsoft.AspNetCore.Mvc;

namespace SJ.Node.Cli.Api.Controllers.Bases;

[Route("api/cli/[controller]")]
[SwaggerApiGroup(SwaggerApiGroupNames.NodeCli)]
[Authorize]
public class CliBaseController : BaseController
{
}