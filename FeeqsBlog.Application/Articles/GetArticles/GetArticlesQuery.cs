using FeeqsBlog.Domain.Articles;
using MediatR;

namespace FeeqsBlog.Application.Articles.GetArticles
{
    public sealed record GetArticlesQuery : IRequest<List<Article>>;
}
