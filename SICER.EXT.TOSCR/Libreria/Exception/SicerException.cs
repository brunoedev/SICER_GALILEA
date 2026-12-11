using System;

namespace SICER.EXT.TOSCR.Libreria.Exception.SicerException
{
    [Serializable()]
    public class SicerException : System.Exception
    {
        public SicerException() : base() { }
        public SicerException(string message) : base(message) { }
        public SicerException(string message, System.Exception inner) : base(message, inner) { }

        // A constructor is needed for serialization when an
        // exception propagates from a remoting server to the client.
        protected SicerException(System.Runtime.Serialization.SerializationInfo info,
            System.Runtime.Serialization.StreamingContext context) : base(info, context) { }
    }
}
