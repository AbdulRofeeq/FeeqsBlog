using MediatR;

namespace FeeqsBlog.Application.Articles.UpdateArticle
{
    public sealed record UpdateArticleCommand(int Id, string Title, string? Content, bool IsPublished)
        : IRequest<bool>;
}
