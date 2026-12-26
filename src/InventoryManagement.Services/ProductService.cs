using InventoryManagement.Repositories;
using InventoryManagement.Services.Mappings;
using InventoryManagement.Services.Models.Location;
using InventoryManagement.Services.Models.Partner;
using InventoryManagement.Services.Models.Product;
using InventoryManagement.Services.Models.Volume;


namespace InventoryManagement.Services
{
    public interface IProductService
    {
        CreateProductResult Create(CreateProductRequest request);

        EditProductResult Edit(EditProductRequest request);

        DeleteProductResult Delete(int id, int codLocal, int codParc);

        ProductResult? GetById(int codProd, int idLoc, int idForn);

        IList<ProductResult> List();

        IList<VolumeResult> GetVolume();

        IList<PartnerResult> GetPartner();

        IList<LocationResult> GetLocation();

    }

    public class ProductService : IProductService
    {

        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public CreateProductResult Create(CreateProductRequest request)
        {
            var result = new CreateProductResult();

            //Implemnetar depois // ArgumentNullException.ThrowIfNull(request, nameof(request));

            var locActive = _productRepository.GetLocation(request.CodLocal);
            bool isActive = locActive.Any(l => l.Active == "S");

            if (!isActive)
            {
                result.ErrorMessage = "Não foi possível salvar o produto no local de estoque indicado, pois ele está inativo. Reative o local na aba *Locais*.";
                return result;
            }

            var parActive = _productRepository.GetPartner(request.CodParc);
            isActive = parActive.Any(p => p.Active == "S");

            if (!isActive)
            {
                result.ErrorMessage = "Não foi possível salvar o produto com o Fornecedor indicado, pois ele está inativo. Reative o Fornecedor na aba *Parceiros*.";
                return result;
            }

            var affectedRows = _productRepository.Insert(request.MapToProduct());

            if (affectedRows == 0)
            {
                result.ErrorMessage = "Erro ao criar o produto.";
                return result;
            }

            result.Sucess = true;
            return result;
        }

        public EditProductResult Edit(EditProductRequest request)
        {
            var result = new EditProductResult();
            
            var existingProduct = _productRepository.GetById(request.CodProd);

            if (existingProduct == null)
            {
                result.ErrorMessage = "Produto não encontrado na base de dados.";
                return result;
            }

            var parActive = _productRepository.GetPartner(request.CodParc);
            bool isActive = parActive.Any(p => p.Active == "S");

            if (!isActive)
            {
                result.ErrorMessage = "Não foi possível atualizar o produto com o Fornecedor indicado, pois ele está inativo. Reative o Fornecedor na aba *Parceiros*.";
                return result;
            }

            var affectedRows = _productRepository.Update(request.MapToProduct());
            if (affectedRows == 0)
            {
                result.ErrorMessage = "Erro ao editar o produto.";
                return result;
            }

            result.Sucess = true;
            return result;
        }

        public DeleteProductResult Delete(int id, int codLocal, int codParc)
        {
            var result = new DeleteProductResult();
            
            var exists = _productRepository.GetById(id);

            if(exists == null)
            {
                result.ErrorMessage = "Produto não encontrado.";
                return result;
            }

            var affectedRows = _productRepository.Delete(id, codLocal, codParc);

            if (affectedRows == 0)
            {
                result.ErrorMessage = "Não foi possível excluir o produto. Verifique se ele não está vinculado a movimentações de estoque.";
                return result;
            }

            result.Sucess = true;
            return result;
        }

        public IList<VolumeResult> GetVolume()
        {
            var volumeList = _productRepository.GetVolume();
            var listResult = volumeList.Select(v => v.MapToProductVolumeResult()).ToList();

            return listResult;
        }

        public IList<PartnerResult> GetPartner()
        {
            var partnerList = _productRepository.GetPartner();
            var listResult = partnerList.Select(p => p.MapToProductPartnerResult()).ToList();

            return listResult;
        }

        public IList<LocationResult> GetLocation()
        {
            var locationList = _productRepository.GetLocation();
            var listResult = locationList.Select(l => l.MapToProductLocationResult()).ToList();
            return listResult;
        }

        public IList<ProductResult> List()
        {
            var productList = _productRepository.List();
            var listResult = productList.MapToListProductResult();
            return listResult;
        }

        public ProductResult? GetById(int codProd, int idloc, int idsup)
        {
            var product = _productRepository.GetById(codProd, idloc, idsup);

            if (product == null)
            {
                return null;
            }

            var result = product.MapToProductResult();
            return result;
        }

    };

}
