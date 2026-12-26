using InventoryManagement.Services.Models.Product;
using InventoryManagement.Web.Models.Product;

namespace InventoryManagement.Web.Mappings
{
    public static class ProductMapping
    {
        public static CreateProductRequest MapToProduct (this CreateViewModel model)
        {
            return new CreateProductRequest
            {
                Description = model.Description!,
                Codvol = (int)model.Codvol!,
                Mark = model.Mark!,
                Price = (int)model.Price!,
                CodParc = (int)model.CodParc!,
                Cost = (decimal)model.Cost!,
                Quantity = (decimal)model.Quantity!,
                CodLocal = (int)model.CodLocal!,
                StockMin = (decimal)model.StockMin!,
                StockMax = (decimal)model.StockMax!
            };
        }

        public static ListViewModel MapToProductListViewModel(this ProductResult model)
        {
            return new ListViewModel
            {
                CodProd = model.CodProd,
                Description = model.Description,
                CodVol = model.CodVol,
                DescrVol = model.DescrVol!,
                Cost = model.Cost,
                Quantity = model.Quantity,
                CodLocal = model.CodLocal,
                Local = model.Local!,
                CodParc = model.CodParc,
                Supplier = model.Supplier!,
                Mark = model.Mark!,
                Price = model.Price,
                DhCad = model.DhCad,
                DhAlter = model.DhAlter,
                Active = model.Active!
            };
        }

        public static EditProductRequest MapToProductRequest(this EditViewModel model)
        {
            return new EditProductRequest
            {
                CodProd = model.CodProd,
                Description = model.Description,
                CodVol = (int)model.CodVol!,
                Cost = (decimal)model.Cost!,
                CodParc = (int)model.CodParc!,
                CodLocal = (int)model.CodLocal!,
                Quantity = (int)model.Quantity!,
                StockMin = (decimal)model.StockMin!,
                StockMax = (decimal)model.StockMax!,
                Mark = model.Mark,
                Price = (decimal)model.Price!,
                Active = model.Active
            };
        }

        public static EditViewModel MapToEditViewModel(this ProductResult model)
        {
            return new EditViewModel
            {
                CodProd = model.CodProd,
                Description = model.Description,
                CodVol = model.CodVol,
                CodParc = model.CodParc,
                CodLocal = model.CodLocal,
                Cost = model.Cost,
                Quantity = model.Quantity,
                Mark = model.Mark,
                Price = model.Price,
                Active = model.Active,
                StockMin = model.StockMin,
                StockMax = model.StockMax,
            };
        }

        public static EditLoadViewModel MapToLoad (this EditViewModel model)
        {
            return new EditLoadViewModel
            {
                CodVol = model?.CodVol,
                CodLocal = model?.CodLocal,
                CodSupplier = model?.CodParc,
                Active = model?.Active
            };
        }
    }
}

