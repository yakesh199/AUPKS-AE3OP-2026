using GenericsApp.Models;

namespace GenericsApp.Data;

public class InMemoryRepository<T> : IRepository<T> where T : IEntity
{
    private readonly Dictionary<int, T> items = new Dictionary<int, T>();

    public void Add(T item)
    {
        if (!items.TryAdd(item.Id, item))
        {
            throw new InvalidOperationException($"ID {item.Id} is already in use.");
        }
    }

    public T? GetById(int id)
    {
        return items.GetValueOrDefault(id);
    }

    public IReadOnlyList<T> GetAll()
    {
        return items.Values.ToList();
    }

    public bool Remove(int id)
    {
        return items.Remove(id);
    }
}
