using System;
using System.Collections.Generic;
using System.Text;

namespace UniversityRegistration.Exceptions
{
    public class RegistrationException : Exception
    {
        public RegistrationException(string message)
            : base(message)
        {
        }
    }
}
