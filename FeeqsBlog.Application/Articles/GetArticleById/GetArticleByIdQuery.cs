using FeeqsBlog.Domain.Articles;
using MediatR;

namespace FeeqsBlog.Application.Articles.GetArticleById
{
    public sealed record GetArticleByIdQuery(int Id) : IRequest<Article?>;
}
