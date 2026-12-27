using FeeqsBlog.Domain.Articles;
using Microsoft.EntityFrameworkCore;

namespace FeeqsBlog.Infrastructure.Repositories
{
    public sealed class ArticleRepository(ApplicationDbContext context) : IArticleRepository
    {
        public async Task<List<Article>> GetPublishedArticlesAsync(CancellationToken cancellationToken = default)
        {
            return await context.Articles
                .AsNoTracking()
                .Where(article => article.IsPublished)
                .OrderByDescending(article => article.DatePublished)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<Article>> GetAllArticlesAsync(CancellationToken cancellationToken = default)
        {
            return await context.Articles
                .AsNoTracking()
                .OrderByDescending(article => article.DateUpdated ?? article.DateCreated)
                .ToListAsync(cancellationToken);
        }

        public Task<Article?> GetArticleByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return context.Articles
                .AsNoTracking()
                .SingleOrDefaultAsync(article => article.Id == id, cancellationToken);
        }

        public Task<Article?> GetPublishedArticleByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return context.Articles
                .AsNoTracking()
                .SingleOrDefaultAsync(
                    article => article.Id == id && article.IsPublished,
                    cancellationToken);
        }

        public async Task<Article> CreateArticleAsync(Article article, CancellationToken cancellationToken = default)
        {
            context.Articles.Add(article);
            await context.SaveChangesAsync(cancellationToken);
            return article;
        }

        public async Task UpdateArticleAsync(Article article, CancellationToken cancellationToken = default)
        {
            context.Articles.Update(article);
            await context.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> DeleteArticleAsync(int id, CancellationToken cancellationToken = default)
        {
            var article = await context.Articles.FindAsync([id], cancellationToken);
            if (article is null)
            {
                return false;
            }

            context.Articles.Remove(article);
            await context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
