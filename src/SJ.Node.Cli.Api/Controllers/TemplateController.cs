using Microsoft.AspNetCore.Mvc;
using SJ.Node.Cli.Api.Controllers.Bases;
using SJ.Node.Cli.Api.Primary.Contracts;

namespace SJ.Node.Cli.Api.Controllers;

public class TemplateController : CliBaseController
{
    /// <summary>
    /// 创建模板
    /// </summary>
    /// <param name="command"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<IActionResult> CreateTemplate(CreateTemplateCommand command, CancellationToken cancellationToken)
    {
        await Mediator.SendAsync(command, cancellationToken);
        return Ok();
    }

    /// <summary>
    /// 获取模板
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpGet("list")]
    [ProducesResponseType(typeof(GetTemplateListResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTemplateList([FromQuery] GetTemplateListRequest request,
        CancellationToken cancellationToken)
    {
        var response =
            await Mediator.RequestAsync<GetTemplateListRequest, GetTemplateListResponse>(request, cancellationToken);
        return Ok(response);
    }

    /// <summary>
    /// 发布模板
    /// </summary>
    /// <param name="command"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpPost("publish")]
    public async Task<IActionResult> PublishTemplate(PublishTemplateCommand command,
        CancellationToken cancellationToken)
    {
        await Mediator.SendAsync(command, cancellationToken);
        return Ok();
    }

    /// <summary>
    /// 删除模板
    /// </summary>
    /// <param name="command"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpDelete]
    public async Task<IActionResult> RemoveTemplate([FromQuery] RemoveTemplateCommand command,
        CancellationToken cancellationToken)
    {
        await Mediator.SendAsync(command, cancellationToken);
        return Ok();
    }

    /// <summary>
    /// 编辑模板
    /// </summary>
    /// <param name="command"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpPut]
    public async Task<IActionResult> UpdateTemplate(UpdateTemplateCommand command, CancellationToken cancellationToken)
    {
        await Mediator.SendAsync(command, cancellationToken);
        return Ok();
    }

    /// <summary>
    /// 获取单个模板详情
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpGet("detail")]
    [ProducesResponseType(typeof(GetSingleTemplateDetailResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSingleTemplateDetail([FromQuery] GetSingleTemplateDetailRequest request,
        CancellationToken cancellationToken)
    {
        var response =
            await Mediator.RequestAsync<GetSingleTemplateDetailRequest, GetSingleTemplateDetailResponse>(request,
                cancellationToken);
        return Ok(response);
    }
}