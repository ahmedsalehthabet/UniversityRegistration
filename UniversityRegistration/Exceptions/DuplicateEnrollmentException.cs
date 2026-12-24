using System;
using System.Collections.Generic;
using System.Text;

namespace UniversityRegistration.Exceptions
{
    public class DuplicateEnrollmentException : RegistrationException
    {
        public DuplicateEnrollmentException(string message)
            : base(message)
        {
        }
    }
}
