using FeeqsBlog.Domain.Articles;
using MediatR;

namespace FeeqsBlog.Application.Articles.GetArticleById
{
    public sealed class GetArticleByIdQueryHandler(IArticleRepository articleRepository)
        : IRequestHandler<GetArticleByIdQuery, Article?>
    {
        public Task<Article?> Handle(GetArticleByIdQuery request, CancellationToken cancellationToken)
        {
            return articleRepository.GetPublishedArticleByIdAsync(request.Id, cancellationToken);
        }
    }
}
