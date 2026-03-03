using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Exceptions
{
    public class AuthException : BusinessException
    {
        public AuthException(ErrorCodes code) : base(code) { }
    }

    public class UserException : BusinessException
    {
        public UserException(ErrorCodes code) : base(code) { }
    }

    public class FarmException : BusinessException
    {
        public FarmException(ErrorCodes code) : base(code) { }
    }

    public class AnimalException : BusinessException
    {
        public AnimalException(ErrorCodes code) : base(code) { }
    }

    public class ProductException : BusinessException
    {
        public ProductException(ErrorCodes code) : base(code) { }
    }
}
