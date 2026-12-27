using FeeqsBlog.Domain.Articles;
using MediatR;

namespace FeeqsBlog.Application.Articles.CreateArticle
{
    public sealed record CreateArticleCommand(string Title, string? Content, bool IsPublished)
        : IRequest<Article>;
}
