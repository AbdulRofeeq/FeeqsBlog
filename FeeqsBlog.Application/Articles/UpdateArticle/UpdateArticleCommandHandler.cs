using FeeqsBlog.Domain.Articles;
using MediatR;

namespace FeeqsBlog.Application.Articles.UpdateArticle
{
    public sealed class UpdateArticleCommandHandler(IArticleRepository articleRepository)
        : IRequestHandler<UpdateArticleCommand, bool>
    {
        public async Task<bool> Handle(UpdateArticleCommand request, CancellationToken cancellationToken)
        {
            var article = await articleRepository.GetArticleByIdAsync(request.Id, cancellationToken);
            if (article is null)
            {
                return false;
            }

            var now = DateTime.UtcNow;
            article.Title = request.Title.Trim();
            article.Content = request.Content?.Trim();
            article.IsPublished = request.IsPublished;
            article.DateUpdated = now;

            if (request.IsPublished && article.DatePublished == default)
            {
                article.DatePublished = now;
            }

            if (!request.IsPublished)
            {
                article.DatePublished = default;
            }

            await articleRepository.UpdateArticleAsync(article, cancellationToken);
            return true;
        }
    }
}
