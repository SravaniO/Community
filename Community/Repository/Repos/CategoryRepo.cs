using Community.Repository.Entities;
using Community.Repository.Interfaces;
using Dapper;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Data;

namespace Community.Repository.Repos
{
    public class CategoryRepo : ICategory
    {
        private readonly ICommunityContext _context;

        public CategoryRepo(ICommunityContext context)
        {
            _context = context;
        }

        public Category CreateCategory(Category category)
        {
            using (var connection = _context.CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@CategoryName", category.CategoryName);

                return connection.QuerySingleOrDefault<Category>(
                    "dbo.CreateCategory",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
            }
        }

        public List<Category> GetAllCategories()
        {
            using (var connection = _context.CreateConnection())
            {
                return connection.Query<Category>(
                    "dbo.GetAllCategories",
                    commandType: CommandType.StoredProcedure
                ).ToList();
            }
        }

        public Category GetCategoryById(int categoryId)
        {
            using (var connection = _context.CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@CategoryId", categoryId);

                return connection.QuerySingleOrDefault<Category>(
                    "dbo.GetCategoryById",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
            }
        }

        public bool DeleteCategory(int categoryId)
        {
            using (var connection = _context.CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@CategoryId", categoryId);

                int rowsAffected = connection.Execute(
                    "dbo.DeleteCategory",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return rowsAffected > 0; 
            }
        }

       
    }
}
