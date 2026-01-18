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
internal class AlreadyExistingObject : ApplicationException
{
    public AlreadyExistingObject(string objName) : base("Данный объект уже существует " + objName) { }

    public AlreadyExistingObject() : base() { }

    public AlreadyExistingObject(string message, Exception exception) : base(message, exception) { }

    public AlreadyExistingObject(SerializationInfo info, StreamingContext context) : base(info, context) { }
}
