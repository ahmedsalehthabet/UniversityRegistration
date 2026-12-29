using System;
using System.Collections.Generic;
using System.Text;
using UniversityRegistration.Models.Academics;
using UniversityRegistration.Models.People;
using UniversityRegistration.Registration;

namespace UniversityRegistration.Reports
{
    internal class Transcript
    {
        public string

             GetTranscript(Student student, RegistrationService registrationService)

        {
            String result = "Student Transcript\n";
            result += "Student Name: " + student.Name + "\n";
            result += "Completed Courses: " + student.CompletedCoursesCount + " \n";


            for (int i = 0; i < registrationService.EnrollmentCount; i++)//يمر على كل التسجيلات 
            {
                Enrollment Enrollment = registrationService.GetEnrollment(i);//ويتاكد ان التسجيل يخص الطالب المطلوب
                if (Enrollment.Student.Id == student.Id)
                {
                    result += "Course: " + Enrollment.Section.Course.Name + "\n";


                    if (Enrollment.Grade != null)//لو الطالب متسجل وعنده درجة
                    {
                        result += "Grade: " + Enrollment.Grade.GradeLetter + "\n";
                    }
                    else
                        result += "Grade:In Progress";


                }
            }
            return result;

        }
    }
}
    


