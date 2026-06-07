namespace TotalChainEcommerceApiNet.Domain.Interfaces;

public interface IRepository<T> where T : class
{
    Task<T?> GetById(string id);
    Task Add(T entity);
    void Update(T entity);
    void Delete(T entity);
    Task Save();
}
