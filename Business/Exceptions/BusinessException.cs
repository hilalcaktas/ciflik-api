using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Exceptions
{
    public class BusinessException : Exception
    {
        public ErrorCodes Code { get; }
        public int StatusCode { get; }

        public BusinessException(ErrorCodes code, int statusCode = 400)
            : base(ErrorMessages.Get(code))
        {
            Code = code;
            StatusCode = statusCode;
        }
    }
}
