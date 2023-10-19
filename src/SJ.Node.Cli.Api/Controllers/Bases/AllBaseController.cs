using SJ.Node.Cli.Api.Engines.SwaggerEngines;
using Microsoft.AspNetCore.Mvc;

namespace SJ.Node.Cli.Api.Controllers.Bases;

[Route("api/app/[controller]")]
[Route("api/web/[controller]")]
[SwaggerApiGroup(true)]
public class AllBaseController : BaseController
{
}