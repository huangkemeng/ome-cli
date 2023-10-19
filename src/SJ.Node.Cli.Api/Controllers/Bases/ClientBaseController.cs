using SJ.Node.Cli.Api.Engines.SwaggerEngines;
using Microsoft.AspNetCore.Mvc;

namespace SJ.Node.Cli.Api.Controllers.Bases;

[Route("api/cli/[controller]")]
[SwaggerApiGroup(SwaggerApiGroupNames.NodeClient)]
public class ClientBaseController : BaseController
{
}