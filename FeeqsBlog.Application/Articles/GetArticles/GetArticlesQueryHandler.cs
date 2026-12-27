using FeeqsBlog.Domain.Articles;
using MediatR;

namespace FeeqsBlog.Application.Articles.GetArticles
{
    public sealed class GetArticlesQueryHandler(IArticleRepository articleRepository)
        : IRequestHandler<GetArticlesQuery, List<Article>>
    {
        public Task<List<Article>> Handle(GetArticlesQuery request, CancellationToken cancellationToken)
        {
            return articleRepository.GetPublishedArticlesAsync(cancellationToken);
        }
    }
}
