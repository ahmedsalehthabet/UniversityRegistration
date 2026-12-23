using System;
using System.Collections.Generic;
using System.Text;

namespace UniversityRegistration.Utilities
{
    // Provides validation methods shared across the project.
    public static class InputValidator
    {
        // Ensures a string is not null/empty/whitespace.
        public static void ValidateRequiredString(
            string value, string PropName)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException(
                    $"{PropName} cannot be empty.");
        }
        // Ensures a number or id is greater than zero.
        public static void ValidatePositiveNumber(
            int value, string PropName)
        {
            if (value <= 0)
                throw new ArgumentException(
                    $"{PropName} must be positive.");
        }
    }
}