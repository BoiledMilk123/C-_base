using ProjectElectricLocomotive.Drawnings;
using ProjectElectricLocomotive.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectElectricLocomotive.CollectionGenericObjects;

/// <summary>
/// Класс - хранилище коллекций
/// </summary>
/// <typeparam name="T"></typeparam>
public class StorageCollection<T>
    where T : DrawningLocomotive
{
    /// <summary>
    /// Словарь с коллекциями
    /// </summary>
    readonly Dictionary<CollectionInfo, ICollectionGenericObjects<T>> _storages;

    /// <summary>
    /// Возвращение списка названий коллекций
    /// </summary>
    public List<CollectionInfo> Keys => _storages.Keys.ToList();

    /// <summary>
    /// Ключевое слово, с которого должен начинаться файл
    /// </summary>
    private readonly string _collectionKey = "CollectionStorage";

    /// <summary>
    /// Разделитель для записи ключа и значения элемента словаря
    /// </summary>
    private readonly string _separatorForKeyValue = "|";

    /// <summary>
    /// Разделитель для записей коллекции данных в файл
    /// </summary>
    private readonly string _separatorItems = ";";

    /// <summary>
    /// Конструктор
    /// </summary>
    public StorageCollection()
    {
        _storages = new Dictionary<CollectionInfo, ICollectionGenericObjects<T>>();
    }

    /// <summary>
    /// Добавление коллекции в хранилище
    /// </summary>
    /// <param name="name">Имя коллекции</param>
    /// <param name="collectionType">Тип коллекции</param>
    public void AddCollection(string name, CollectionType collectionType)
    {
        // проверка что name не пустой и нет в словаре записи с таким ключом
        // логика добавления
        CollectionInfo collectionInfo = new(name, collectionType, string.Empty);
        if (string.IsNullOrEmpty(collectionInfo.Name) || _storages.ContainsKey(collectionInfo)) return;
        if (collectionType == CollectionType.Massive)
        {
            _storages[collectionInfo] = new MassiveGenericObjects<T>();
        }
        else if (collectionType == CollectionType.List)
        {
            _storages[collectionInfo] = new ListGenericObjects<T>();
        }
        
    }

    /// <summary>
    /// Удаление коллекции
    /// </summary>
    /// <param name="name">Имя коллекции</param>
    public void DelCollection(string name) 
    {
        var obj = new CollectionInfo(name, CollectionType.None, string.Empty);
        if (!_storages.ContainsKey(obj)) return;
        _storages.Remove(obj);
    }

    public ICollectionGenericObjects<T>? this[int index]
    {
        get
        {
            if (index >= 0 && index < _storages.Count)
            {
                return _storages.ElementAt(index).Value;
            }
            else
            {
                return null;
            }
        }
    }


    /// <summary>
    /// Сохранение информации по автомобилям в хранилице в файл
    /// </summary>
    /// <param name="filename">Путь и имя файла</param>
    public void SaveData(string filename)
    {
        if (File.Exists(filename))
        {
            File.Delete(filename);
        }

        if (_storages.Count == 0) throw new NoCollectionExpection("В хранилище отсутствуют коллекции для сохранения");

        using (StreamWriter writer = new StreamWriter(filename))
        {
            writer.WriteLine(_collectionKey);
            foreach (KeyValuePair<CollectionInfo, ICollectionGenericObjects<T>> value in _storages)
            {
                writer.Write($"{value.Key}{_separatorForKeyValue}{value.Value.MaxCount}{_separatorForKeyValue}");
                writer.Write(_separatorItems);

                foreach (T? item in value.Value.GetItems())
                {
                    string data = item?.GetDataForSave() ?? string.Empty;
                    if (!string.IsNullOrEmpty(data))
                    {
                        writer.Write(data + _separatorItems);
                    }
                }
                writer.WriteLine();
            }
        }
    }

    /// <summary>
    /// Загрузка информации по автомобилям в хранилище из файла
    /// </summary>
    /// <param name="filename">Путь и имя файла</param>
    public void LoadData(string filename)
    {
        if (!File.Exists(filename)) throw new FileNotFoundException("Файл не существует");

        using (StreamReader reader = new StreamReader(filename))
        {
            string line = reader.ReadLine();

            if (line == null)
            {
                throw new FileIsEmptyException("В файле нет данных");
            }
            if (!line.Equals(_collectionKey))
            {
                throw new FileHasWrongDataExpextion("В файле неверные данные");
            }

            _storages.Clear();

            while (line != null)
            {
                string[] record = line.Split(_separatorForKeyValue, StringSplitOptions.RemoveEmptyEntries);

                if (record.Length != 3)
                {
                    line = reader.ReadLine();
                    continue;
                }

                CollectionInfo? collectionInfo = CollectionInfo.GetCollectionInfo(record[0]) ??
                    throw new Exception("Не удалось определить информацию коллекции: " + record[0]);

                ICollectionGenericObjects<T>? collection = StorageCollection<T>.CreateCollection(collectionInfo.CollectionType);

                if (collection == null) throw new NullCollectionExpection("Не удалось создать коллекцию"); ;

                collection.MaxCount = Convert.ToInt32(record[1]);

                string[] set = record[2].Split(_separatorItems, StringSplitOptions.RemoveEmptyEntries);

                foreach (string elem in set)
                {
                    if (elem?.CreateDrawningLocomotive() is T locomotive)
                    {
                        try
                        {
                            collection.Insert(locomotive, new DrawningLocomotiveEqutables());
                        }
                        catch(Exception ex)
                        {
                            throw new CollectionOwerflowException("Коллекция переполнена", ex);
                        }
                    }
                }
                _storages.Add(collectionInfo, collection);

                line = reader.ReadLine();
            }
        }
    }

    /// <summary>
    /// Создание коллекции по типу
    /// </summary>
    /// <param name="collectionType"></param>
    /// <returns></returns>
    private static ICollectionGenericObjects<T>? CreateCollection(CollectionType collectionType)
    {
        return collectionType switch
        {
            CollectionType.Massive => new MassiveGenericObjects<T>(),
            CollectionType.List => new ListGenericObjects<T>(),
            _ => null,
        };
    }
}
