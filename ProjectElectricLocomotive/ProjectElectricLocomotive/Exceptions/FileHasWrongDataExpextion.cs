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
internal class FileHasWrongDataExpextion : ApplicationException
{
    public FileHasWrongDataExpextion() : base() { }

    public FileHasWrongDataExpextion(string message) : base("Файл имеет неверные данные: " + message) { }

    public FileHasWrongDataExpextion(string message, Exception exception) : base(message, exception) { }

    public FileHasWrongDataExpextion(SerializationInfo info, StreamingContext context) : base(info, context) { }
}
