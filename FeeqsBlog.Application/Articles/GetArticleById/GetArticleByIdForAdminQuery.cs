using FeeqsBlog.Domain.Articles;
using MediatR;

namespace FeeqsBlog.Application.Articles.GetArticleById
{
    public sealed record GetArticleByIdForAdminQuery(int Id) : IRequest<Article?>;
}
