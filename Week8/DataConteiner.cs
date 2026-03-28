using System.Linq;

namespace Week8;
using System.Collections.Generic;

public class DataConteiner<T> where T : DataItem
{
    private readonly List<T> _items = new();

    public void AddItem(T item)
    {
        _items.Add(item);
    }

    public long GetTotalSize()
    {
        return _items.Sum(item => item.GetSize());
    }
}