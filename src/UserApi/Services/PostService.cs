using FluentValidation;
using UserApi.DTOs;

namespace UserApi.Services;

public sealed class PostService(
    IJsonPlaceholderClient jsonPlaceholderClient,
    IValidator<CreatePostRequest> validator) : IPostService
{
    public Task<IReadOnlyList<PostDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return jsonPlaceholderClient.GetPostsAsync(cancellationToken);
    }

    public async Task<PostDto> CreateAsync(CreatePostRequest request, CancellationToken cancellationToken = default)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        return await jsonPlaceholderClient.CreatePostAsync(request, cancellationToken);
    }
}
