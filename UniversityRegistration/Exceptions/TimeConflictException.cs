using System;
using System.Collections.Generic;
using System.Text;

namespace UniversityRegistration.Exceptions
{
    public class TimeConflictException : RegistrationException
    {
        public TimeConflictException(string message)
            : base(message)
        {
        }
    }
}
