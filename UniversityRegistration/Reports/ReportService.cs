using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using UniversityRegistration.Grading;
using UniversityRegistration.Models.Academics;
using UniversityRegistration.Models.People;
using UniversityRegistration.Registration;

namespace UniversityRegistration.Reports
{
    internal class ReportService
    {
        // Report 1: Nearly Full Sections
        public string GetNearlyFullSections(Section[] sections, RegistrationService registrationService)
        {
            string result = "Nearly Full Sections\n";

            for (int i = 0; i < sections.Length; i++)
            {
                int count = registrationService.CountEnrolled(sections[i]);

                double percentage = (double)count / sections[i].Capacity * 100;

                if (percentage >= 80)
                {
                    result += "Section: " + sections[i].Id + "\n";
                    result += "Percentage: " + percentage + "%\n";
                }
            }

            return result;
        }

        // Report 2: Students on Probation
        public string GetStudentsOnProbation(RegistrationService registrationService)
        {
            string result = "Students on Probation\n";

            AcademicStanding academicStanding = new AcademicStanding();

            for (int i = 0; i < registrationService.EnrollmentCount; i++)
            {
                Enrollment enrollment = registrationService.GetEnrollment(i);

                bool alreadyChecked = false;

                for (int j = 0; j < i; j++)
                {
                    Enrollment previousEnrollment = registrationService.GetEnrollment(j);

                    if (previousEnrollment.Student.Id == enrollment.Student.Id)
                    {
                        alreadyChecked = true;
                        break;
                    }
                }

                if (!alreadyChecked)
                {
                    GPACalculator gpaCalculator = new GPACalculator();

                    bool hasGrade = false;

                    for (int j = i; j < registrationService.EnrollmentCount; j++)
                    {
                        Enrollment currentEnrollment = registrationService.GetEnrollment(j);

                        if (currentEnrollment.Student.Id == enrollment.Student.Id &&
                            currentEnrollment.Grade != null)
                        {
                            gpaCalculator.AddGrade(currentEnrollment.Grade);
                            hasGrade = true;
                        }
                    }

                    double gpa = gpaCalculator.CalculateGPA();

                    if (hasGrade && academicStanding.Checkstanding(gpa) == "Probation")
                    {
                        result += "Student: " + enrollment.Student.Name + "\n";
                        result += "GPA: " + gpa + "\n";
                    }
                }
            }

            return result;
        }

        // Report 3: Grade Distribution
        public string GetGradeDistribution(RegistrationService registrationService)
        {
            string result = "Grade Distribution\n";

            int a = 0;
            int b = 0;
            int c = 0;
            int d = 0;
            int f = 0;

            for (int i = 0; i < registrationService.EnrollmentCount; i++)
            {
                Enrollment enrollment = registrationService.GetEnrollment(i);

                if (enrollment.Grade != null)
                {
                    if (enrollment.Grade.GradeLetter == 'A')
                        a++;
                    else if (enrollment.Grade.GradeLetter == 'B')
                        b++;
                    else if (enrollment.Grade.GradeLetter == 'C')
                        c++;
                    else if (enrollment.Grade.GradeLetter == 'D')
                        d++;
                    else if (enrollment.Grade.GradeLetter == 'F')
                        f++;
                }
            }

            result += "A: " + a + " Students\n";
            result += "B: " + b + " Students\n";
            result += "C: " + c + " Students\n";
            result += "D: " + d + " Students\n";
            result += "F: " + f + " Students\n";

            return result;
        }
    }
}


            