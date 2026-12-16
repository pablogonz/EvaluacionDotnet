using UserApi.DTOs;

namespace UserApi.Services;

public sealed class JsonPlaceholderClient(HttpClient httpClient) : IJsonPlaceholderClient
{
    private const string PostsEndpoint = "posts";

    public async Task<IReadOnlyList<PostDto>> GetPostsAsync(CancellationToken cancellationToken = default)
    {
        var posts = await httpClient.GetFromJsonAsync<List<PostDto>>(PostsEndpoint, cancellationToken);
        return posts ?? new List<PostDto>();
    }

    public async Task<PostDto> CreatePostAsync(CreatePostRequest request, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync(PostsEndpoint, request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var createdPost = await response.Content.ReadFromJsonAsync<PostDto>(cancellationToken);
        return createdPost ?? throw new HttpRequestException("La API externa devolvió una respuesta vacía.");
    }
}
