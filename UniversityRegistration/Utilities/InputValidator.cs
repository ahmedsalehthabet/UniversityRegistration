using System;
using System.Collections.Generic;
using System.Text;
using UniversityRegistration.Models.Academics;
using static System.Runtime.InteropServices.JavaScript.JSType;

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
 
        // Ensures a Course Object is not Null.
        public static void ValidateObject(
            object value, string PropName)
        {
            if (value == null)
                throw new ArgumentException(
                    $"{PropName} cannot be NULL.");
        }

        // Ensures Date is valide.
        public static void ValidateDate(
            DateTime Day1, DateTime Day2)
        {
            if (Day1 >= Day2)
                throw new ArgumentException(
                    "End date must be after start date.");
        }

        // Ensures Time is valide.
        public static void ValidateTime(
           TimeSpan start, TimeSpan end)
        {
            int SHour = start.Hours;
            int EHour = end.Hours;
            int SMinutes = start.Minutes;
            int EMinutes = end.Minutes;

            // TimeSpan.Zero = (00:00:00) , TimeSpan.FromDays(1) = (23:59:59)
            if (start < TimeSpan.Zero || start >= TimeSpan.FromDays(1) ||
                end < TimeSpan.Zero || end >= TimeSpan.FromDays(1))
                throw new ArgumentException("Time Value Is Not Valid.");

            if ((SHour < 0 || SHour > 23) || (EHour < 0 || EHour > 23))
                throw new ArgumentException("Hour Value Is Not Valid.");

            if ((SMinutes < 0 || SMinutes > 59) || (EMinutes < 0 || EMinutes > 59))
                throw new ArgumentException("Minute Value Is Not Valid.");
        }
    }
}