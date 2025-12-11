using ProyectoU3LadoCliente.Models.Entities;

namespace ProyectoU3LadoCliente.Repositories
{
    public class Repository<T> where T : class
    {
        public EstructurasDbContext Context { get; }

        public Repository(EstructurasDbContext Context)
        {
            this.Context = Context;
        }

        public IEnumerable<T> GetAll()
        {
            return Context.Set<T>();
        }

        public T? Get(object id)
        {
            return Context.Find<T>(id);
        }

        public void Insert(T entity)
        {
            Context.Add(entity);
            Context.SaveChanges();
        }

        public void Update(T entity)
        {
            Context.Update(entity);
            Context.SaveChanges();
        }

        public void Delete(object id)
        {
            var entity = Get(id);
            if (entity != null)
            {
                Context.Remove(entity);
                Context.SaveChanges();
            }
        }
    }
}
