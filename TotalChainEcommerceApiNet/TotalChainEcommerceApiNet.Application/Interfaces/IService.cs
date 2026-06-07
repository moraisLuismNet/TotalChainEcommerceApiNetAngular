using TotalChainEcommerceApiNet.Domain.DTOs;

namespace TotalChainEcommerceApiNet.Application.Interfaces;

public interface IService<T, TI, TU> where T : class
{
    List<string> Errors { get; }
    Task<IEnumerable<T>> GetAll();
    Task<T> GetById(string id);
    Task<T> Add(TI tInsertDTO);
    Task<T> Update(string id, TU tUpdateDTO);
    Task<T> Delete(string id);
}
