using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ProjectElectricLocomotive.Exceptions;

/// <summary>
/// Класс, описывающий ошибку, что по указанной позиции нет элемента 
/// </summary>
[Serializable]
internal class FileIsEmptyException : ApplicationException
{

    public FileIsEmptyException() : base() { }

    public FileIsEmptyException(string message) : base("Файл пустой: " + message) { }

    public FileIsEmptyException(string message, Exception exception) : base(message, exception) { }

    public FileIsEmptyException(SerializationInfo info, StreamingContext context) : base(info, context) { }
}
