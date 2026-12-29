
using UniversityRegistration.Models.People;
using UniversityRegistration.Registration;

namespace UniversityRegistration.Grading
{
    internal class GPACalculator
    {
        private double totalPoints;
        private int totalGrades;

        // Add Grade
        public void AddGrade(Grade grade)
        {
            totalPoints = totalPoints + grade.GetPoints();
            totalGrades = totalGrades + 1;
        }

        // Calculate Simple GPA
        public double CalculateGPA()
        {
            if (totalGrades == 0)
                return 0;

            return totalPoints / totalGrades;
        }

        // Calculate Student GPA
        public double CalculateGPA(
            Student student,
            RegistrationService registrationService)
        {
            double totalWeightedPoints = 0;
            int totalCreditHours = 0;

            for (int i = 0; i < registrationService.EnrollmentCount; i++)
            {
                Enrollment enrollment =
                    registrationService.GetEnrollment(i);

                if (enrollment.Student.Id == student.Id &&
                    enrollment.HasGrade)
                {
                    int creditHours =
                        enrollment.Section.Course.CreditHours;

                    totalWeightedPoints +=
                        enrollment.Grade.GetPoints() * creditHours;

                    totalCreditHours += creditHours;
                }
            }

            if (totalCreditHours == 0)
                return 0;

            return totalWeightedPoints / totalCreditHours;
        }

        // Calculate Cumulative GPA
        public double CalculateCumulativeGPA(
            Student student,
            RegistrationService registrationService)
        {
            return CalculateGPA(student, registrationService);
        }
    }
}
