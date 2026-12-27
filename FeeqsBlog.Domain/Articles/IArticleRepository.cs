namespace FeeqsBlog.Domain.Articles
{
    public interface IArticleRepository
    {
        Task<List<Article>> GetPublishedArticlesAsync(CancellationToken cancellationToken = default);
        Task<List<Article>> GetAllArticlesAsync(CancellationToken cancellationToken = default);
        Task<Article?> GetArticleByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<Article?> GetPublishedArticleByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<Article> CreateArticleAsync(Article article, CancellationToken cancellationToken = default);
        Task UpdateArticleAsync(Article article, CancellationToken cancellationToken = default);
        Task<bool> DeleteArticleAsync(int id, CancellationToken cancellationToken = default);
    }
}
