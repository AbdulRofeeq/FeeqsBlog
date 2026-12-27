using FeeqsBlog.Domain.Articles;
using MediatR;

namespace FeeqsBlog.Application.Articles.GetAllArticles
{
    public sealed class GetAllArticlesQueryHandler(IArticleRepository articleRepository)
        : IRequestHandler<GetAllArticlesQuery, List<Article>>
    {
        public Task<List<Article>> Handle(GetAllArticlesQuery request, CancellationToken cancellationToken)
        {
            return articleRepository.GetAllArticlesAsync(cancellationToken);
        }
    }
}
