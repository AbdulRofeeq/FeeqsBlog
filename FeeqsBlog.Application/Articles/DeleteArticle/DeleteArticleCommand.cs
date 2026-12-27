using MediatR;

namespace FeeqsBlog.Application.Articles.DeleteArticle
{
    public sealed record DeleteArticleCommand(int Id) : IRequest<bool>;
}
