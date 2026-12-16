using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserApi.DTOs;
using UserApi.Services;

namespace UserApi.Controllers;

[ApiController]
[Authorize]
[Route("api/posts")]
[Produces("application/json")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status502BadGateway)]
public sealed class PostsController(IPostService postService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<PostDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PostDto>>> GetAll(CancellationToken cancellationToken)
    {
        var posts = await postService.GetAllAsync(cancellationToken);
        return Ok(posts);
    }

    [HttpPost]
    [ProducesResponseType(typeof(PostDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PostDto>> Create(
        [FromBody] CreatePostRequest request,
        CancellationToken cancellationToken)
    {
        var createdPost = await postService.CreateAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, createdPost);
    }
}
