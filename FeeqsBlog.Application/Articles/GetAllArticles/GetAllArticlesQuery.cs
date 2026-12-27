using FeeqsBlog.Domain.Articles;
using MediatR;

namespace FeeqsBlog.Application.Articles.GetAllArticles
{
    public sealed record GetAllArticlesQuery : IRequest<List<Article>>;
}
