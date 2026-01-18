using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ProjectElectricLocomotive.Exceptions;

/// <summary>
/// Класс, описывающий переполнение коллекции
/// </summary>
[Serializable]
internal class CollectionOwerflowException : ApplicationException
{
    public CollectionOwerflowException(int count) : base("В коллекции превышено допустимое количество: count " + count) { }

    public CollectionOwerflowException() : base() { }

    public CollectionOwerflowException(string message) : base(message) { }

    public CollectionOwerflowException(string message, Exception exception) : base(message, exception) { }

    public CollectionOwerflowException(SerializationInfo info, StreamingContext context) : base(info, context) { }
}
