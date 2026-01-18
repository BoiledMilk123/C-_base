using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ProjectElectricLocomotive.Exceptions;

[Serializable]
internal class NullCollectionExpection : ApplicationException
{
    public NullCollectionExpection() : base() { }

    public NullCollectionExpection(string message) : base(message) { }

    public NullCollectionExpection(string message, Exception exception) : base(message, exception) { }

    public NullCollectionExpection(SerializationInfo info, StreamingContext context) : base(info, context) { }
}
