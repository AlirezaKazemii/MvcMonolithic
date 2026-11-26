using MvcMonolithic.ApplicationServices.Dtos.ProductDtos;
using MvcMonolithic.Models.DomainModels.ProductAggregate;

namespace MvcMonolithic.ApplicationServices.Services.Contracts
{
    public interface IProductApplicationService
    {
        #region Create()
        Task Create(CreateProductDto postProductDto);
        #endregion

        #region GetAll()
        Task<IEnumerable<GetProductDto>> GetAll();
        #endregion

        #region GetById()
        Task<GetProductByIdDto> GetById(Guid id);
        #endregion

        #region Delete()
        Task Delete(DeleteProductDto deleteProductDto);
        #endregion

        #region Update()
        Task Update(UpdateProductDto putProductDto);
        #endregion
    }
}
