using Northwind.Business.Abstract;
using Northwind.Business.Utilities;
using Northwind.Business.ValidationRules.FluentValidation;
using Northwind.Data.Abstract;
using Northwind.Entities.Concrete;


namespace Northwind.Business.Concrete
{
	public class ProductManager : IProductService
	{
		private readonly IProductDal _productDal;

		public ProductManager(IProductDal productDal)
		{
			_productDal = productDal;
		}

		public void Add(Urunler urunler)
		{
			ValidationTools.Validate(new ProductValidator(), urunler);
			_productDal.Add(urunler);
		}

		public void Delete(Urunler urunler)
		{
            _productDal.Delete(urunler);
		
		}

		public List<Urunler> GetAll()
		{
			return _productDal.GetAll();
		}

		public List<Urunler> GetProduct(string productName)
		{
			return _productDal.GetAll(x => x.UrunAdi.ToLower().Contains(productName.ToLower()));
		}

		public List<Urunler> GetProductByCategoryID(int id)
		{

			return _productDal.GetAll(x => x.KategoriID == id);

		}

		public void Update(Urunler urunler)
		{
		   _productDal.Update(urunler);
		}

	}
}
