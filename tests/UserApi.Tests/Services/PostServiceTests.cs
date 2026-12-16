using System.Net;
using FluentValidation;
using UserApi.DTOs;
using UserApi.Services;
using UserApi.Tests.Helpers;
using UserApi.Validators;

namespace UserApi.Tests.Services;

public class PostServiceTests
{
    private static PostService CreateService(FakeHttpMessageHandler handler)
    {
        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://jsonplaceholder.typicode.com/")
        };

        return new PostService(new JsonPlaceholderClient(httpClient), new CreatePostRequestValidator());
    }

    [Fact]
    public async Task GetAllAsync_ReturnsPostsFromExternalApi()
    {
        const string json = """
            [
              { "userId": 1, "id": 1, "title": "Título 1", "body": "Cuerpo 1" },
              { "userId": 1, "id": 2, "title": "Título 2", "body": "Cuerpo 2" }
            ]
            """;
        var handler = new FakeHttpMessageHandler(HttpStatusCode.OK, json);

        var posts = await CreateService(handler).GetAllAsync();

        Assert.Equal(2, posts.Count);
        Assert.Equal("Título 1", posts[0].Title);
        Assert.Equal(HttpMethod.Get, handler.LastRequest!.Method);
        Assert.Equal("https://jsonplaceholder.typicode.com/posts", handler.LastRequest.RequestUri!.ToString());
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_PostsAndReturnsCreatedPost()
    {
        const string json = """{ "userId": 1, "id": 101, "title": "Nuevo", "body": "Contenido" }""";
        var handler = new FakeHttpMessageHandler(HttpStatusCode.Created, json);

        var created = await CreateService(handler).CreateAsync(new CreatePostRequest
        {
            UserId = 1,
            Title = "Nuevo",
            Body = "Contenido"
        });

        Assert.Equal(101, created.Id);
        Assert.Equal(HttpMethod.Post, handler.LastRequest!.Method);
    }

    [Fact]
    public async Task CreateAsync_InvalidRequest_ThrowsValidationAndDoesNotCallApi()
    {
        var handler = new FakeHttpMessageHandler(HttpStatusCode.Created, "{}");

        await Assert.ThrowsAsync<ValidationException>(() => CreateService(handler).CreateAsync(new CreatePostRequest()));
        Assert.Equal(0, handler.CallCount);
    }

    [Fact]
    public async Task GetAllAsync_ExternalApiFails_ThrowsHttpRequestException()
    {
        var handler = new FakeHttpMessageHandler(HttpStatusCode.InternalServerError, "{}");

        await Assert.ThrowsAsync<HttpRequestException>(() => CreateService(handler).GetAllAsync());
    }
}
