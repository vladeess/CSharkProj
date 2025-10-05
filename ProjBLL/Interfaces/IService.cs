namespace ProjBLL.Interfaces
{
    public interface IService<T> where T : IDTO
    {
        void Add(T item);
        void Update(T item);
        void DeleteByKey(string key);
        T? FindByKey(string key);
        List<T> GetAll();
    }
}