using Microsoft.AspNetCore.Mvc;
using SJ.Node.Cli.Api.Controllers.Bases;
using SJ.Node.Cli.Api.Primary.Contracts;

namespace SJ.Node.Cli.Api.Controllers;

public class ScriptController : CliBaseController
{
    /// <summary>
    /// 创建脚本
    /// </summary>
    /// <param name="command"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<IActionResult> CreateScript(CreateScriptCommand command, CancellationToken cancellationToken)
    {
        await Mediator.SendAsync(command, cancellationToken);
        return Ok();
    }

    /// <summary>
    /// 获取脚本
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpGet("list")]
    [ProducesResponseType(typeof(GetScriptListResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTemplateList([FromQuery] GetScriptListRequest request,
        CancellationToken cancellationToken)
    {
        var response =
            await Mediator.RequestAsync<GetScriptListRequest, GetScriptListResponse>(request, cancellationToken);
        return Ok(response);
    }

    /// <summary>
    /// 发布脚本
    /// </summary>
    /// <param name="command"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpPost("publish")]
    public async Task<IActionResult> PublishScript(PublishScriptCommand command, CancellationToken cancellationToken)
    {
        await Mediator.SendAsync(command, cancellationToken);
        return Ok();
    }

    /// <summary>
    /// 查看脚本内容
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpGet("content/view")]
    [ProducesResponseType(typeof(ViewScriptContentResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> ViewScriptContent([FromQuery] ViewScriptContentRequest request,
        CancellationToken cancellationToken)
    {
        var response =
            await Mediator.RequestAsync<ViewScriptContentRequest, ViewScriptContentResponse>(request,
                cancellationToken);
        return Ok(response);
    }

    /// <summary>
    /// 删除脚本
    /// </summary>
    /// <param name="command"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpDelete]
    public async Task<IActionResult> RemoveScript([FromQuery] RemoveScriptCommand command,
        CancellationToken cancellationToken)
    {
        await Mediator.SendAsync(command, cancellationToken);
        return Ok();
    }

    /// <summary>
    /// 更新脚本
    /// </summary>
    /// <param name="command"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpPut]
    public async Task<IActionResult> UpdateScript(UpdateScriptCommand command, CancellationToken cancellationToken)
    {
        await Mediator.SendAsync(command, cancellationToken);
        return Ok();
    }

    /// <summary>
    /// 获取单个脚本详情
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpGet("detail")]
    [ProducesResponseType(typeof(GetSingleScriptDetailResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSingleScriptDetail([FromQuery] GetSingleScriptDetailRequest request,
        CancellationToken cancellationToken)
    {
        var response =
            await Mediator.RequestAsync<GetSingleScriptDetailRequest, GetSingleScriptDetailResponse>(request,
                cancellationToken);
        return Ok(response);
    }
}