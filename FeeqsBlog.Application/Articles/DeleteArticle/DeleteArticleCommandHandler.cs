using FeeqsBlog.Domain.Articles;
using MediatR;

namespace FeeqsBlog.Application.Articles.DeleteArticle
{
    public sealed class DeleteArticleCommandHandler(IArticleRepository articleRepository)
        : IRequestHandler<DeleteArticleCommand, bool>
    {
        public Task<bool> Handle(DeleteArticleCommand request, CancellationToken cancellationToken)
        {
            return articleRepository.DeleteArticleAsync(request.Id, cancellationToken);
        }
    }
}
