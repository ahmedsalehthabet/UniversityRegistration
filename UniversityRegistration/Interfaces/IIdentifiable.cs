using System;
using System.Collections.Generic;
using System.Text;

namespace UniversityRegistration.Interfaces
{
    // Defines a common contract for object's Id
    public interface IIdentifiable
    {
        int Id { get; }
    }
}
