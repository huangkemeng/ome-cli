using SJ.Node.Cli.Api.FilterAndMiddlewares;
using SJ.Node.Cli.Api.Middlewares;
using Mediator.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SJ.Node.Cli.Api.Controllers.Bases;

[ApiController]
// [Authorize]
[TypeFilter(typeof(AutoResolveFilter))]
[TypeFilter(typeof(HandleTimezoneResultFilter))]
public class BaseController : ControllerBase
{
    [AutoResolve] public IMediator Mediator { get; set; }
}