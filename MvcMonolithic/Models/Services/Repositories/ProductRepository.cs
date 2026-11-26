using Microsoft.EntityFrameworkCore;
using MvcMonolithic.Models.DomainModels.ProductAggregate;
using MvcMonolithic.Models.Services.Contracts;

namespace MvcMonolithic.Models.Services.Repositories
{
    public class ProductRepository : IProductRepository
    {
        #region Private Fields
        private readonly ApplicationDbContext _context;
        #endregion

        #region Constructor
        public ProductRepository(ApplicationDbContext applicationDbContext)
        {
            _context = applicationDbContext;
        }
        #endregion

        #region implementation of IPersonRepository

        #region Insert()
        public async Task Insert(Product product)
        {
            _context.Add(product);
            await _context.SaveChangesAsync();
        }
        #endregion

        #region SelectAll()
        public async Task<IEnumerable<Product>> SelectAll()
        {
            return await _context.Products.ToListAsync();
        }
        #endregion

        #region SelectById()
        public async Task<Product?> SelectById(Guid id)
        {
            return await _context.Products.FindAsync(id);
        }
        #endregion

        #region Delete()
        public async Task Delete(Product product)
        {
            _context.Remove(product);
            await _context.SaveChangesAsync();
        }
        #endregion

        #region Update()
        public async Task Update(Product product)
        {
            _context.Update(product);
            await _context.SaveChangesAsync();
        }
        #endregion

        #endregion
    }
}
