using Northwind.Business.Abstract;
using Northwind.Data.Abstract;
using Northwind.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Business.Concrete
{
	public class CategoryManager : ICategoryService
	{

		/* 
		 Dependency Injection Nedir ?
		  // IOC container ne işe yarar neden onemli Ninject,Autofac ve .net core kendine ait dı mekanizması vardır. Autofac neden kullanmalıyım .netcore kendi lifecycle arasındaki fark nedir* 
		Solid nedir ? Single Responsibility : Tek sorumluluk ilkesidir. bir metot sadece bir görev yapmalıdır örnegin sadece add operasyonu yapıyorsa farklı bir operasyon yapmamalıdır. 
		 OpenClosed: Bir metot gelişmeye acık olmalıdır değişmeye kapalı olmalıdır
		 Liskov
		 Interface 
		 Dependency Inversion


		//Fluent Validation kullanacagız neden kullanacagız cunku validasyon icin kullanmalıyız içeriye boş gereksiz kirlik veri almamak icin validasyon yapacagız hem .net kendi validasyon aracı vardır. hemde ekstra thirt party tool olarak'ta fluent validation vardır. 


		//public class EfEntityRepositoryBase<TEntity, TContext> : IEntityRepository<TEntity> where TEntity : class, IEntity, new() where TContext : DbContext, new()
		medium.com bir account olusturup DI konusu ve solid ilkeleri ile alakalı bir makale yayınlayabiliriz. 

		github.com ' abi account microsoft hesabu ile onumuzdeki hem bu konuları görecegiz git konusunu görecegiz. 
		 */

		private readonly ICategoryDal _categoryDal;

		public CategoryManager(ICategoryDal categoryDal)
		{
			_categoryDal = categoryDal;
		}

		public void Add(Kategoriler kategoriler)
		{
			//if (kategoriler.KategoriAdi=null)// OPENCLOSED
			//{
			//	"message":"KategoriAdİ BOŞ OLMAMALIDIR. "
			//}
			//categoryDal.Delete(kategoriler);// BU OPEN CLSED AYKIRI VE SİNGLERESP AYKIRIDIR. 
			_categoryDal.Add(kategoriler);
		}

		public void Delete(Kategoriler kategoriler)
		{
			_categoryDal.Delete(kategoriler);
		}

		public List<Kategoriler> GetAll()
		{
          return _categoryDal.GetAll();
		}

		public List<Kategoriler> GetCategory(int id)
		{
			return _categoryDal.GetAll(x => x.KategoriID == id);

		}

		public void Update(Kategoriler kategoriler)
		{
			_categoryDal.Update(kategoriler);

		}
	}
}
