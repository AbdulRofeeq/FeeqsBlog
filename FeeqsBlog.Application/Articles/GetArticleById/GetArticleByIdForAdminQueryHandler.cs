using FeeqsBlog.Domain.Articles;
using MediatR;

namespace FeeqsBlog.Application.Articles.GetArticleById
{
    public sealed class GetArticleByIdForAdminQueryHandler(IArticleRepository articleRepository)
        : IRequestHandler<GetArticleByIdForAdminQuery, Article?>
    {
        public Task<Article?> Handle(GetArticleByIdForAdminQuery request, CancellationToken cancellationToken)
        {
            return articleRepository.GetArticleByIdAsync(request.Id, cancellationToken);
        }
    }
}
