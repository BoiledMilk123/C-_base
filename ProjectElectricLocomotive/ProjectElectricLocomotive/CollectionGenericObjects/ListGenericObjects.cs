using ProjectElectricLocomotive.Drawnings;
using ProjectElectricLocomotive.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectElectricLocomotive.CollectionGenericObjects;

public class ListGenericObjects<T> : ICollectionGenericObjects<T>
    where T : DrawningLocomotive
{
    /// <summary>
    /// Список объектов, которые храним
    /// </summary>
    private readonly List<T?> _collection;

    /// <summary>
    /// Максимально допустимое число объектов в списке
    /// </summary>
    private int _maxCount;

    public int Count => _collection.Count;

    public int MaxCount
    {
        get
        {
            return _collection.Count;
        }
        set
        {
            if (value > 0)
            {
                _maxCount = value;
            }
        }
    }

    public CollectionType GetCollectionType => CollectionType.List;

    /// <summary>
    /// Конструктор
    /// </summary>
    public ListGenericObjects()
    {
        _collection = new();
    }
    public T? Get(int position)
    {
        // проверка позиции
        try
        {
            if (_collection[position] == null) throw new ObjectNotFoundException(position);
            return _collection[position];
        }
        catch (IndexOutOfRangeException)
        {
            throw new PositionOutOfCollectionException(position);
        }
    }

    public int Insert(T obj, IEqualityComparer<DrawningLocomotive?>? comparer = null)
    {
        if (_collection.Contains(obj, comparer)) throw new AlreadyExistingObject(obj.GetDataForSave());
        if (Count == _maxCount) throw new CollectionOwerflowException(Count);
        _collection.Add(obj);
        return Count;
    }

    public int Insert(T obj, int position, IEqualityComparer<DrawningLocomotive?>? comparer = null)
    {
        // проверка, что не превышено максимальное количество элементов
        // проверка позиции
        // вставка по позиции

        if (_collection.Contains(obj, comparer)) throw new AlreadyExistingObject(obj.GetDataForSave());

        if (position > MaxCount) throw new CollectionOwerflowException(position);

        if (obj == null) throw new ArgumentNullException(nameof(obj));

        _collection.Insert(position, obj);
        return position;

    }

    public T Remove(int position)
    {
        // проверка позиции
        // удаление объекта из списка
        try
        {
            T obj = _collection[position];
            _collection.RemoveAt(position);
            return obj;
        }
        catch (IndexOutOfRangeException)
        {
            throw new PositionOutOfCollectionException(position);
        }

    }

    public IEnumerable<T?> GetItems()
    {
        for (int i = 0; i < _collection.Count; ++i)
        {
            yield return _collection[i];
        }
    }

    public void CollectionSort(IComparer<T?> comparer)
    {
        _collection.Sort(comparer);
    }

}
