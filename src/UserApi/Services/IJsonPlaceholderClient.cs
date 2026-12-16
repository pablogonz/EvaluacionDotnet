using UserApi.DTOs;

namespace UserApi.Services;

public interface IJsonPlaceholderClient
{
    Task<IReadOnlyList<PostDto>> GetPostsAsync(CancellationToken cancellationToken = default);
    Task<PostDto> CreatePostAsync(CreatePostRequest request, CancellationToken cancellationToken = default);
}
