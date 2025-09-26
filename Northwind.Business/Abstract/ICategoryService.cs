using Northwind.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Business.Abstract
{
	public interface ICategoryService
	{
		List<Kategoriler> GetAll();
		List<Kategoriler> GetCategory(int id);
		void Add(Kategoriler kategoriler);
		void Update(Kategoriler kategoriler);
		void Delete(Kategoriler kategoriler);
	}

}
