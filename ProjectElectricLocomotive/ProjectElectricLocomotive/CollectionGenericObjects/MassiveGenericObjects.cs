using ProjectElectricLocomotive.Drawnings;
using ProjectElectricLocomotive.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectElectricLocomotive.CollectionGenericObjects;

/// <summary>
/// Параметризованный набор объектов
/// </summary>
/// <typeparam name="T">Параметр: ограничение - ссылочный тип</typeparam>
public class MassiveGenericObjects<T> : ICollectionGenericObjects<T>
    where T : DrawningLocomotive
{
    /// <summary>
    /// Массив объектов, которые храним
    /// </summary>
    private T?[] _collection;

    public int Count => _collection.Length;

    public int MaxCount
    {
        get
        {
            return _collection.Length;
        }
        set
        {
            if (value > 0)
            {
                if (_collection.Length > 0)
                {
                    Array.Resize(ref _collection, value);
                }
                else _collection = new T?[value];
            }
        }
    }

    public CollectionType GetCollectionType => CollectionType.Massive;

    

    /// <summary>
    /// Конструктор
    /// </summary>
    public MassiveGenericObjects()
    {
        _collection = Array.Empty<T?>();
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
        // вставка в свободное место набора
        if (_collection.Contains(obj, comparer)) throw new AlreadyExistingObject(obj.GetDataForSave());
        for (int i = 0; i < Count; ++i)
        {
            if (_collection[i] == null)
            {
                _collection[i] = obj;
                return i;
            }
        }
        throw new CollectionOwerflowException(Count);


    }
    public int Insert(T obj, int position, IEqualityComparer<DrawningLocomotive?>? comparer = null)
    {
        // проверка позиции
        // проверка, что элемент массива по этой позиции пустой, если нет, то
        // ищется свободное место после этой позиции и идет вставка туда, если нет после, ищем до
        // вставка

        if (_collection.Contains(obj, comparer)) throw new AlreadyExistingObject(obj.GetDataForSave());

        if (_collection[position] == null)
        {
            _collection[position] = obj;
            return position;
        }
        else
        {
            for (int i = 1; i < Count; ++i)
            {
                if (_collection[position + i] == null)
                {
                    _collection[position + i] = obj;
                    return position + i;
                }
                for (i = position - 1; i >= 0; i--)
                {
                    if (_collection[i] == null)
                    {
                        _collection[i] = obj;
                        return i;
                    }
                }
            }
        }
        throw new CollectionOwerflowException(Count);

    }
    public T? Remove(int position)
    {
        //// проверка позиции
        //// удаление объекта из массива, присвоив элементу массива значение null

        try
        {
            T removedObject = _collection[position];
            if (removedObject == null) throw new ObjectNotFoundException(position);
            _collection[position] = null;
            return removedObject;
        }
        catch (IndexOutOfRangeException)
        {
            throw new PositionOutOfCollectionException(position);
        }
        
    }

    public IEnumerable<T> GetItems()
    {
        for( int i = 0; i < _collection.Length; ++i ) 
        {
            yield return _collection[i];
        }
    }

    public void CollectionSort(IComparer<T?> comparer)
    {
        if (_collection?.Length > 0)
        {
            Array.Sort(_collection, comparer);
            Array.Reverse(_collection);
        }
    }

}
