using Microsoft.EntityFrameworkCore;
using Northwind.Data.Abstract;
using Northwind.Entities.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Northwind.Data.Concrete.EntityFramework;

public class EfEntityRepositoryBase<TEntity, TContext> : IEntityRepository<TEntity> where TEntity : class, IEntity, new() where TContext : DbContext, new()
{

	/*
	 EfEntityRepositoryBase : TEntity ve TContext olmalıdır IEntityRepositoryden türemelidir. ve class olmalıdır aynı zamanda IEntityden türemiş bir class olmalıdır ve DBContextten türemiş context nesnem olmalıdır newlenebilmelidri. 
	 
	 */
	public void Add(TEntity entity)
	{
		using (TContext ctx = new TContext())
		{
			var addedEntity = ctx.Entry(entity);
			addedEntity.State = EntityState.Added;
			ctx.SaveChanges();
		}
	}

	public void Delete(TEntity entity)
	{
		using (TContext ctx = new TContext())
		{
			var deletedEntity = ctx.Entry(entity);
			deletedEntity.State = EntityState.Deleted;
			ctx.SaveChanges();
		}
	}

	public TEntity Get(Expression<Func<TEntity, bool>> filter)
	{
		using (TContext ctx = new TContext())
		{
			return ctx.Set<TEntity>().SingleOrDefault(filter);
			//db.Urunler.SingleOrDefault(x=>x.UrunID=7);
		}
	}

	public List<TEntity> GetAll(Expression<Func<TEntity, bool>> filter = null)
	{
		using (TContext ctx= new TContext())
		{
			return filter ==null ?ctx.Set<TEntity>().ToList():ctx.Set<TEntity>().Where(filter).ToList();
		}
	}

	public void Update(TEntity entity)
	{
		using (TContext ctx= new TContext())
		{
			var updatedEntity = ctx.Entry(entity);
			updatedEntity.State = EntityState.Modified;
			ctx.SaveChanges();
		}
		
	}
}
