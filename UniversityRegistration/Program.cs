using UniversityRegistration.Grading;

namespace UniversityRegistration
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Grade grade = new Grade();
            grade.GradeLetter = 'C';
            Console.WriteLine(grade.GetPoints());
        }
    }
}
