using System;
using System.Collections.Generic;
using System.Text;

namespace UniversityRegistration.Exceptions
{
    public class CreditLimitException : RegistrationException
    {
        public CreditLimitException(string message)
            : base(message)
        {
        }
    }
}
