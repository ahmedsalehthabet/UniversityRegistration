using System;
using System.Collections.Generic;
using System.Text;

namespace UniversityRegistration.Exceptions
{
    public class PrerequisiteNotMetException : RegistrationException
    {
        public PrerequisiteNotMetException(string message)
            : base(message)
        {
        }
    }
}
