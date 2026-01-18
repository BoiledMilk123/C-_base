using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ProjectElectricLocomotive.Exceptions;

[Serializable]
internal class NoCollectionExpection : ApplicationException
{
    public NoCollectionExpection() : base() { }

    public NoCollectionExpection(string message) : base(message) { }

    public NoCollectionExpection(string message, Exception exception) : base(message, exception) { }

    public NoCollectionExpection(SerializationInfo info, StreamingContext context) : base(info, context) { }
}
