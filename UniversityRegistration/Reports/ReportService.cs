using System;
using System.Collections.Generic;
using System.Text;
using UniversityRegistration.Models.Academics;
using UniversityRegistration.Registration;

namespace UniversityRegistration.Reports
{
    internal class ReportService
    {

        //دالة تطبع الشعب القريبة من الامتلاء ومصفوفة لعدد السكاشن اللي موجودة ونستقبل خدمة التسجيل عشان نعرف الطلاب المتسجلين
        public void CompputeSectionsPercentage(Section[] sections, RegistrationService registrationService)
        {
            Console.WriteLine("NearlyFullSection");
            for (int i = 0; i < sections.Length; i++)//بنلف على السكاشن
            {

                int count = registrationService.CountEnrolled(sections[i]);
                //هنحسب نسبة الاماكن المحجوزة عدد الطلاب على سعة الشعبة*100
                double percentage = (double)count / sections[i].Capacity * 100;
                sections[i].Percentage = percentage;

            }
               
        }


    }
}
