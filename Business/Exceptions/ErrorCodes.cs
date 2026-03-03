using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Exceptions
{
    public enum ErrorCodes
    {
        // Auth - 1...
        UsernameAlreadyExists = 1001,
        InvalidCredentials = 1002,

        // User - 2...
        UserNotFound = 2001,
        UsernameAlreadyTaken = 2002,

        // Farm - 3...
        FarmNotFound = 3001,
        FarmAlreadyExists = 3002,

        // Animal - 4...
        InvalidAnimalType = 4001,
        InsufficientBalance = 4002,
        FarmRequiredToBuyAnimal = 4003,
        AnimalNotFound = 4004,

        // Product - 5...
        ProductNotFound = 5001,
    }
}
