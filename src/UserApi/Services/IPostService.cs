using UserApi.DTOs;

namespace UserApi.Services;

public interface IPostService
{
    Task<IReadOnlyList<PostDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<PostDto> CreateAsync(CreatePostRequest request, CancellationToken cancellationToken = default);
}
