using Opc.Ua;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace OPCUATestClientValueMultiple.Classes
{
    internal class DataValueExt
    {
        public string Variable { get; set; }
        public object Value { get; set; }
        public StatusCode StatusCode { get; set; }
        internal DataValueExt(string variable, object value, StatusCode statusCode)
        {
            Variable = variable;
            Value = value;
            StatusCode = statusCode;
        }
    }
}
