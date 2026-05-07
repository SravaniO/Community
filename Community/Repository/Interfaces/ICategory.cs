using Community.Repository.Entities;

namespace Community.Repository.Interfaces
{
    public interface ICategory
    {
        Category CreateCategory(Category category);
        List<Category> GetAllCategories();
        Category GetCategoryById(int categoryId);
        bool DeleteCategory(int categoryId);

        
    }
}
