using FeeqsBlog.Domain.Articles;

namespace FeeqsBlog.Application.Articles
{
    public interface IArticleService
    {
        Task<List<Article>> GetAllArticlesAsync();
    }
}
