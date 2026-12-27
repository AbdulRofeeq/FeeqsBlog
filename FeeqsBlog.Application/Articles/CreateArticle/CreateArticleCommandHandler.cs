using FeeqsBlog.Domain.Articles;
using MediatR;

namespace FeeqsBlog.Application.Articles.CreateArticle
{
    public sealed class CreateArticleCommandHandler(IArticleRepository articleRepository)
        : IRequestHandler<CreateArticleCommand, Article>
    {
        public Task<Article> Handle(CreateArticleCommand request, CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;
            var article = new Article
            {
                Title = request.Title.Trim(),
                Content = request.Content?.Trim(),
                DatePublished = request.IsPublished ? now : default,
                IsPublished = request.IsPublished,
                DateCreated = now,
                DateUpdated = now
            };

            return articleRepository.CreateArticleAsync(article, cancellationToken);
        }
    }
}
