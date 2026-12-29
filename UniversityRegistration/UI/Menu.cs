
using System;
using UniversityRegistration.Grading;
using UniversityRegistration.Models.Academics;
using UniversityRegistration.Models.People;
using UniversityRegistration.Persistence;
using UniversityRegistration.Registration;
using UniversityRegistration.Reports;
using UniversityRegistration.Utilities;

namespace UniversityRegistration.UI
{
    internal class Menu
    {
        // Data Arrays
        private UndergraduateStudent[] _undergraduateStudents;
        private GraduateStudent[] _graduateStudents;
        private Instructor[] _instructors;
        private Course[] _courses;
        private Term[] _terms;
        private Section[] _sections;

        // Services
        private RegistrationService _registrationService;
        private JsonDataStore _store;
        private GPACalculator _gpaCalculator;
        private ReportService _reportService;
        private AcademicStanding _academicStanding;

        // Constructor
        public Menu(
            UndergraduateStudent[] undergraduateStudents,
            GraduateStudent[] graduateStudents,
            Instructor[] instructors,
            Course[] courses,
            Term[] terms,
            Section[] sections,
            RegistrationService registrationService,
            JsonDataStore store)
        {
            _undergraduateStudents = undergraduateStudents;
            _graduateStudents = graduateStudents;
            _instructors = instructors;
            _courses = courses;
            _terms = terms;
            _sections = sections;

            _registrationService = registrationService;
            _store = store;

            _gpaCalculator = new GPACalculator();
            _reportService = new ReportService();
            _academicStanding = new AcademicStanding();
        }

        // ================= Main Menu =================

        public void Run()
        {
            bool running = true;

            while (running)
            {
                Console.Clear();

                Console.WriteLine("========================================");
                Console.WriteLine("       UNIVERSITY REGISTRATION SYSTEM");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Students");
                Console.WriteLine("2. Instructors");
                Console.WriteLine("3. Courses");
                Console.WriteLine("4. Terms");
                Console.WriteLine("5. Sections");
                Console.WriteLine("6. Registration");
                Console.WriteLine("7. Waitlist");
                Console.WriteLine("8. Grading");
                Console.WriteLine("9. Reports");
                Console.WriteLine("0. Exit");
                Console.WriteLine("========================================");

                int choice = ReadInt("Choose an option: ");

                switch (choice)
                {
                    case 1:
                        StudentsMenu();
                        break;
                    case 2:
                        InstructorsMenu();
                        break;
                    case 3:
                        CoursesMenu();
                        break;
                    case 4:
                        TermsMenu();
                        break;
                    case 5:
                        SectionsMenu();
                        break;
                    case 6:
                        RegistrationMenu();
                        break;
                    case 7:
                        WaitlistMenu();
                        break;
                    case 8:
                        GradingMenu();
                        break;
                    case 9:
                        ReportsMenu();
                        break;
                    case 0:
                        SaveAllData();
                        running = false;
                        Message("Data saved. Goodbye!");
                        break;
                    default:
                        Message("Invalid choice!");
                        break;
                }
            }
        }

        // ================= Students =================

        private void StudentsMenu()
        {
            bool back = false;

            while (!back)
            {
                Console.Clear();

                Console.WriteLine("========== STUDENTS ==========");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Delete Student");
                Console.WriteLine("3. View Students");
                Console.WriteLine("4. Student Transcript");
                Console.WriteLine("5. Calculate Student GPA");
                Console.WriteLine("0. Back");

                int choice = ReadInt("Choose an option: ");

                switch (choice)
                {
                    case 1:
                        AddStudent();
                        break;
                    case 2:
                        DeleteStudent();
                        break;
                    case 3:
                        ViewStudents();
                        break;
                    case 4:
                        ViewTranscript();
                        break;
                    case 5:
                        CalculateStudentGPA();
                        break;
                    case 0:
                        back = true;
                        break;
                    default:
                        Message("Invalid choice!");
                        break;
                }
            }
        }

        private void AddStudent()
        {
            Console.Clear();

            Console.WriteLine("1. Undergraduate Student");
            Console.WriteLine("2. Graduate Student");

            int type = ReadInt("Choose student type: ");

            if (type != 1 && type != 2)
            {
                Message("Invalid student type!");
                return;
            }

            string name = ReadString("Student Name: ");
            string email = ReadValidEmail();

            try
            {
                if (type == 1)
                {
                    UndergraduateStudent student =
                        new UndergraduateStudent(
                            IdGenerator.GenerateStudentId(),
                            name,
                            email);

                    UndergraduateStudent[] bigger =
                        new UndergraduateStudent[_undergraduateStudents.Length + 1];

                    Array.Copy(
                        _undergraduateStudents,
                        bigger,
                        _undergraduateStudents.Length);

                    bigger[bigger.Length - 1] = student;
                    _undergraduateStudents = bigger;
                }
                else
                {
                    GraduateStudent student =
                        new GraduateStudent(
                            IdGenerator.GenerateStudentId(),
                            name,
                            email);

                    GraduateStudent[] bigger =
                        new GraduateStudent[_graduateStudents.Length + 1];

                    Array.Copy(
                        _graduateStudents,
                        bigger,
                        _graduateStudents.Length);

                    bigger[bigger.Length - 1] = student;
                    _graduateStudents = bigger;
                }

                SaveAllData();
                Message("Student added successfully!");
            }
            catch (Exception ex)
            {
                Message(ex.Message);
            }
        }

        private void DeleteStudent()
        {
            int id = ReadInt("Enter Student ID: ");

            for (int i = 0; i < _undergraduateStudents.Length; i++)
            {
                if (_undergraduateStudents[i].Id == id)
                {
                    if (HasEnrollment(id))
                    {
                        Message("Cannot delete a student with enrollments or waitlist entries.");
                        return;
                    }

                    UndergraduateStudent[] smaller =
                        new UndergraduateStudent[_undergraduateStudents.Length - 1];

                    for (int j = 0, k = 0;
                         j < _undergraduateStudents.Length; j++)
                    {
                        if (j != i)
                            smaller[k++] = _undergraduateStudents[j];
                    }

                    _undergraduateStudents = smaller;

                    SaveAllData();
                    Message("Student deleted successfully!");
                    return;
                }
            }

            for (int i = 0; i < _graduateStudents.Length; i++)
            {
                if (_graduateStudents[i].Id == id)
                {
                    if (HasEnrollment(id))
                    {
                        Message("Cannot delete a student with enrollments or waitlist entries.");
                        return;
                    }

                    GraduateStudent[] smaller =
                        new GraduateStudent[_graduateStudents.Length - 1];

                    for (int j = 0, k = 0;
                         j < _graduateStudents.Length; j++)
                    {
                        if (j != i)
                            smaller[k++] = _graduateStudents[j];
                    }

                    _graduateStudents = smaller;

                    SaveAllData();
                    Message("Student deleted successfully!");
                    return;
                }
            }

            Message("Student not found!");
        }

        private void ViewStudents()
        {
            Console.Clear();

            Console.WriteLine("========== UNDERGRADUATE STUDENTS ==========");

            if (_undergraduateStudents.Length == 0)
                Console.WriteLine("No undergraduate students found.");

            foreach (UndergraduateStudent student in _undergraduateStudents)
                Console.WriteLine(student + "\n");

            Console.WriteLine("========== GRADUATE STUDENTS ==========");

            if (_graduateStudents.Length == 0)
                Console.WriteLine("No graduate students found.");

            foreach (GraduateStudent student in _graduateStudents)
                Console.WriteLine(student + "\n");

            Pause();
        }

        private Student FindStudent(int id)
        {
            foreach (UndergraduateStudent student in _undergraduateStudents)
            {
                if (student.Id == id)
                    return student;
            }

            foreach (GraduateStudent student in _graduateStudents)
            {
                if (student.Id == id)
                    return student;
            }

            return null;
        }

        private void ViewTranscript()
        {
            int id = ReadInt("Enter Student ID: ");

            Student student = FindStudent(id);

            if (student == null)
            {
                Message("Student not found!");
                return;
            }

            Transcript transcript = new Transcript();

            Console.WriteLine(
                transcript.GetTranscript(student, _registrationService));

            Pause();
        }

        private void CalculateStudentGPA()
        {
            int id = ReadInt("Enter Student ID: ");

            Student student = FindStudent(id);

            if (student == null)
            {
                Message("Student not found!");
                return;
            }

            double gpa = _gpaCalculator.CalculateCumulativeGPA(
                student,
                _registrationService);

            Console.WriteLine("\nStudent: " + student.Name);
            Console.WriteLine("Cumulative GPA: " + gpa.ToString("F2"));
            Console.WriteLine(
                "Academic Standing: " +
                _academicStanding.CheckStanding(gpa));

            Pause();
        }

        // ================= Instructors =================

        private void InstructorsMenu()
        {
            bool back = false;

            while (!back)
            {
                Console.Clear();

                Console.WriteLine("========== INSTRUCTORS ==========");
                Console.WriteLine("1. Add Instructor");
                Console.WriteLine("2. Delete Instructor");
                Console.WriteLine("3. View Instructors");
                Console.WriteLine("0. Back");

                int choice = ReadInt("Choose an option: ");

                switch (choice)
                {
                    case 1:
                        AddInstructor();
                        break;
                    case 2:
                        DeleteInstructor();
                        break;
                    case 3:
                        ViewInstructors();
                        break;
                    case 0:
                        back = true;
                        break;
                    default:
                        Message("Invalid choice!");
                        break;
                }
            }
        }

        private void AddInstructor()
        {
            string name = ReadString("Instructor Name: ");
            string email = ReadValidEmail();

            try
            {
                Instructor instructor = new Instructor(
                    IdGenerator.GenerateInstructorId(),
                    name,
                    email);

                Instructor[] bigger =
                    new Instructor[_instructors.Length + 1];

                Array.Copy(_instructors, bigger, _instructors.Length);

                bigger[bigger.Length - 1] = instructor;
                _instructors = bigger;

                SaveAllData();
                Message("Instructor added successfully!");
            }
            catch (Exception ex)
            {
                Message(ex.Message);
            }
        }

        private void DeleteInstructor()
        {
            int id = ReadInt("Enter Instructor ID: ");

            for (int i = 0; i < _instructors.Length; i++)
            {
                if (_instructors[i].Id == id)
                {
                    for (int j = 0; j < _sections.Length; j++)
                    {
                        if (_sections[j].Instructor.Id == id)
                        {
                            Message("Cannot delete an instructor assigned to a section.");
                            return;
                        }
                    }

                    Instructor[] smaller =
                        new Instructor[_instructors.Length - 1];

                    for (int j = 0, k = 0; j < _instructors.Length; j++)
                    {
                        if (j != i)
                            smaller[k++] = _instructors[j];
                    }

                    _instructors = smaller;

                    SaveAllData();
                    Message("Instructor deleted successfully!");
                    return;
                }
            }

            Message("Instructor not found!");
        }

        private void ViewInstructors()
        {
            Console.Clear();

            Console.WriteLine("========== INSTRUCTORS ==========");

            if (_instructors.Length == 0)
                Console.WriteLine("No instructors found.");

            foreach (Instructor instructor in _instructors)
                Console.WriteLine(instructor + "\n");

            Pause();
        }

        private Instructor FindInstructor(int id)
        {
            foreach (Instructor instructor in _instructors)
            {
                if (instructor.Id == id)
                    return instructor;
            }

            return null;
        }

        // ================= Courses =================

        private void CoursesMenu()
        {
            bool back = false;

            while (!back)
            {
                Console.Clear();

                Console.WriteLine("========== COURSES ==========");
                Console.WriteLine("1. Add Course");
                Console.WriteLine("2. Delete Course");
                Console.WriteLine("3. View Courses");
                Console.WriteLine("4. View Prerequisites");
                Console.WriteLine("0. Back");

                int choice = ReadInt("Choose an option: ");

                switch (choice)
                {
                    case 1:
                        AddCourse();
                        break;
                    case 2:
                        DeleteCourse();
                        break;
                    case 3:
                        ViewCourses();
                        break;
                    case 4:
                        ViewPrerequisites();
                        break;
                    case 0:
                        back = true;
                        break;
                    default:
                        Message("Invalid choice!");
                        break;
                }
            }
        }

        private void AddCourse()
        {
            string code = ReadString("Course Code: ");
            string name = ReadString("Course Name: ");
            int hours = ReadPositiveInt("Credit Hours: ");

            foreach (Course course in _courses)
            {
                if (course.Code.Equals(code, StringComparison.OrdinalIgnoreCase))
                {
                    Message("A course with this code already exists!");
                    return;
                }
            }

            Course[] prerequisites = new Course[0];

            Console.WriteLine("\nAvailable Courses:");

            foreach (Course course in _courses)
                Console.WriteLine(course.Id + " - " + course.Name);

            string answer = ReadString("Add prerequisites? (y/n): ");

            while (answer.Equals("y", StringComparison.OrdinalIgnoreCase))
            {
                int id = ReadInt("Enter prerequisite Course ID: ");

                Course prerequisite = FindCourse(id);

                if (prerequisite == null)
                {
                    Console.WriteLine("Course not found!");
                }
                else if (IsCourseInArray(prerequisites, id))
                {
                    Console.WriteLine("This prerequisite was already added!");
                }
                else
                {
                    Course[] bigger =
                        new Course[prerequisites.Length + 1];

                    Array.Copy(prerequisites, bigger, prerequisites.Length);

                    bigger[bigger.Length - 1] = prerequisite;
                    prerequisites = bigger;
                }

                answer = ReadString("Add another prerequisite? (y/n): ");
            }

            try
            {
                Course newCourse = new Course(
                    IdGenerator.GenerateCourseId(),
                    code,
                    name,
                    hours,
                    prerequisites);

                Course[] newCourses = new Course[_courses.Length + 1];

                Array.Copy(_courses, newCourses, _courses.Length);

                newCourses[newCourses.Length - 1] = newCourse;
                _courses = newCourses;

                SaveAllData();
                Message("Course added successfully!");
            }
            catch (Exception ex)
            {
                Message(ex.Message);
            }
        }

        private bool IsCourseInArray(Course[] courses, int id)
        {
            foreach (Course course in courses)
            {
                if (course.Id == id)
                    return true;
            }

            return false;
        }

        private Course FindCourse(int id)
        {
            foreach (Course course in _courses)
            {
                if (course.Id == id)
                    return course;
            }

            return null;
        }

        private void DeleteCourse()
        {
            int id = ReadInt("Enter Course ID: ");

            for (int i = 0; i < _courses.Length; i++)
            {
                if (_courses[i].Id == id)
                {
                    foreach (Course course in _courses)
                    {
                        foreach (Course prerequisite in course.Prerequisites)
                        {
                            if (prerequisite.Id == id)
                            {
                                Message("Cannot delete a course used as a prerequisite.");
                                return;
                            }
                        }
                    }

                    foreach (Section section in _sections)
                    {
                        if (section.Course.Id == id)
                        {
                            Message("Cannot delete a course assigned to a section.");
                            return;
                        }
                    }

                    Course[] smaller = new Course[_courses.Length - 1];

                    for (int j = 0, k = 0; j < _courses.Length; j++)
                    {
                        if (j != i)
                            smaller[k++] = _courses[j];
                    }

                    _courses = smaller;

                    SaveAllData();
                    Message("Course deleted successfully!");
                    return;
                }
            }

            Message("Course not found!");
        }

        private void ViewCourses()
        {
            Console.Clear();

            Console.WriteLine("========== COURSES ==========");

            if (_courses.Length == 0)
                Console.WriteLine("No courses found.");

            foreach (Course course in _courses)
                Console.WriteLine(course + "\n");

            Pause();
        }

        private void ViewPrerequisites()
        {
            int id = ReadInt("Enter Course ID: ");

            Course course = FindCourse(id);

            if (course == null)
            {
                Message("Course not found!");
                return;
            }

            Console.WriteLine("\nPrerequisites for " + course.Name + ":");

            if (course.Prerequisites.Length == 0)
            {
                Console.WriteLine("No prerequisites.");
            }
            else
            {
                foreach (Course prerequisite in course.Prerequisites)
                {
                    Console.WriteLine(
                        prerequisite.Code + " - " + prerequisite.Name);
                }
            }

            Pause();
        }

        // ================= Terms =================

        private void TermsMenu()
        {
            bool back = false;

            while (!back)
            {
                Console.Clear();

                Console.WriteLine("========== TERMS ==========");
                Console.WriteLine("1. Add Term");
                Console.WriteLine("2. Delete Term");
                Console.WriteLine("3. View Terms");
                Console.WriteLine("0. Back");

                int choice = ReadInt("Choose an option: ");

                switch (choice)
                {
                    case 1:
                        AddTerm();
                        break;
                    case 2:
                        DeleteTerm();
                        break;
                    case 3:
                        ViewTerms();
                        break;
                    case 0:
                        back = true;
                        break;
                    default:
                        Message("Invalid choice!");
                        break;
                }
            }
        }

        private void AddTerm()
        {
            string name = ReadString("Term Name: ");
            DateTime start = ReadDate("Start Date (yyyy-MM-dd): ");
            DateTime end = ReadDate("End Date (yyyy-MM-dd): ");

            if (end <= start)
            {
                Message("End date must be after start date!");
                return;
            }

            try
            {
                Term term = new Term(
                    IdGenerator.GenerateTermId(),
                    name,
                    start,
                    end);

                Term[] bigger = new Term[_terms.Length + 1];

                Array.Copy(_terms, bigger, _terms.Length);
                bigger[bigger.Length - 1] = term;

                _terms = bigger;

                SaveAllData();
                Message("Term added successfully!");
            }
            catch (Exception ex)
            {
                Message(ex.Message);
            }
        }

        private void DeleteTerm()
        {
            int id = ReadInt("Enter Term ID: ");

            for (int i = 0; i < _terms.Length; i++)
            {
                if (_terms[i].Id == id)
                {
                    foreach (Section section in _sections)
                    {
                        if (section.Term.Id == id)
                        {
                            Message("Cannot delete a term assigned to a section.");
                            return;
                        }
                    }

                    Term[] smaller = new Term[_terms.Length - 1];

                    for (int j = 0, k = 0; j < _terms.Length; j++)
                    {
                        if (j != i)
                            smaller[k++] = _terms[j];
                    }

                    _terms = smaller;

                    SaveAllData();
                    Message("Term deleted successfully!");
                    return;
                }
            }

            Message("Term not found!");
        }

        private void ViewTerms()
        {
            Console.Clear();

            Console.WriteLine("========== TERMS ==========");

            if (_terms.Length == 0)
                Console.WriteLine("No terms found.");

            foreach (Term term in _terms)
                Console.WriteLine(term + "\n");

            Pause();
        }

        private Term FindTerm(int id)
        {
            foreach (Term term in _terms)
            {
                if (term.Id == id)
                    return term;
            }

            return null;
        }

        // ================= Sections =================

        private void SectionsMenu()
        {
            bool back = false;

            while (!back)
            {
                Console.Clear();

                Console.WriteLine("========== SECTIONS ==========");
                Console.WriteLine("1. Add Section");
                Console.WriteLine("2. Delete Section");
                Console.WriteLine("3. View Sections");
                Console.WriteLine("0. Back");

                int choice = ReadInt("Choose an option: ");

                switch (choice)
                {
                    case 1:
                        AddSection();
                        break;
                    case 2:
                        DeleteSection();
                        break;
                    case 3:
                        ViewSections();
                        break;
                    case 0:
                        back = true;
                        break;
                    default:
                        Message("Invalid choice!");
                        break;
                }
            }
        }

        private void AddSection()
        {
            if (_courses.Length == 0 ||
                _instructors.Length == 0 ||
                _terms.Length == 0)
            {
                Message("Add Courses, Instructors and Terms first.");
                return;
            }

            Console.WriteLine("Available Courses:");

            foreach (Course course in _courses)
                Console.WriteLine(course.Id + " - " + course.Name);

            int courseId = ReadInt("Course ID: ");
            Course selectedCourse = FindCourse(courseId);

            Console.WriteLine("\nAvailable Instructors:");

            foreach (Instructor instructor in _instructors)
                Console.WriteLine(instructor.Id + " - " + instructor.Name);

            int instructorId = ReadInt("Instructor ID: ");
            Instructor selectedInstructor = FindInstructor(instructorId);

            Console.WriteLine("\nAvailable Terms:");

            foreach (Term term in _terms)
                Console.WriteLine(term.Id + " - " + term.Name);

            int termId = ReadInt("Term ID: ");
            Term selectedTerm = FindTerm(termId);

            if (selectedCourse == null ||
                selectedInstructor == null ||
                selectedTerm == null)
            {
                Message("Invalid Course, Instructor or Term ID.");
                return;
            }

            int capacity = ReadPositiveInt("Capacity: ");

            string dayText = ReadString(
                "Day (Monday, Tuesday, Wednesday, ...): ");

            object parsedDay;

            if (!Enum.TryParse(
                typeof(DayOfWeek),
                dayText,
                true,
                out parsedDay))
            {
                Message("Invalid day!");
                return;
            }

            DayOfWeek day = (DayOfWeek)parsedDay;

            TimeSpan start = ReadTime("Start Time (HH:mm): ");
            TimeSpan end = ReadTime("End Time (HH:mm): ");

            if (end <= start)
            {
                Message("End time must be after start time!");
                return;
            }

            try
            {
                Section section = new Section(
                    IdGenerator.GenerateSectionId(),
                    selectedCourse,
                    selectedInstructor,
                    selectedTerm,
                    capacity,
                    day,
                    start,
                    end);

                Section[] bigger = new Section[_sections.Length + 1];

                Array.Copy(_sections, bigger, _sections.Length);

                bigger[bigger.Length - 1] = section;
                _sections = bigger;

                SaveAllData();
                Message("Section added successfully!");
            }
            catch (Exception ex)
            {
                Message(ex.Message);
            }
        }

        private Section FindSection(int id)
        {
            foreach (Section section in _sections)
            {
                if (section.Id == id)
                    return section;
            }

            return null;
        }

        private void DeleteSection()
        {
            int id = ReadInt("Enter Section ID: ");

            for (int i = 0; i < _sections.Length; i++)
            {
                if (_sections[i].Id == id)
                {
                    for (int j = 0; j < _registrationService.EnrollmentCount; j++)
                    {
                        if (_registrationService.GetEnrollment(j).Section.Id == id)
                        {
                            Message("Cannot delete a section with enrollments.");
                            return;
                        }
                    }

                    for (int j = 0; j < _registrationService.WaitlistCount; j++)
                    {
                        if (_registrationService.GetWaitlistEntry(j).Section.Id == id)
                        {
                            Message("Cannot delete a section with waitlist entries.");
                            return;
                        }
                    }

                    Section[] smaller = new Section[_sections.Length - 1];

                    for (int j = 0, k = 0; j < _sections.Length; j++)
                    {
                        if (j != i)
                            smaller[k++] = _sections[j];
                    }

                    _sections = smaller;

                    SaveAllData();
                    Message("Section deleted successfully!");
                    return;
                }
            }

            Message("Section not found!");
        }

        private void ViewSections()
        {
            Console.Clear();

            Console.WriteLine("========== SECTIONS ==========");

            if (_sections.Length == 0)
                Console.WriteLine("No sections found.");

            foreach (Section section in _sections)
                Console.WriteLine(section + "\n");

            Pause();
        }

        // ================= Registration =================

        private void RegistrationMenu()
        {
            bool back = false;

            while (!back)
            {
                Console.Clear();

                Console.WriteLine("========== REGISTRATION ==========");
                Console.WriteLine("1. Register Student");
                Console.WriteLine("2. Drop Student");
                Console.WriteLine("3. View Enrollments");
                Console.WriteLine("0. Back");

                int choice = ReadInt("Choose an option: ");

                switch (choice)
                {
                    case 1:
                        RegisterStudent();
                        break;
                    case 2:
                        DropStudent();
                        break;
                    case 3:
                        ViewEnrollments();
                        break;
                    case 0:
                        back = true;
                        break;
                    default:
                        Message("Invalid choice!");
                        break;
                }
            }
        }

        private void RegisterStudent()
        {
            int studentId = ReadInt("Student ID: ");
            Student student = FindStudent(studentId);

            int sectionId = ReadInt("Section ID: ");
            Section section = FindSection(sectionId);

            if (student == null || section == null)
            {
                Message("Student or Section not found!");
                return;
            }

            try
            {
                bool registered = _registrationService.Register(student, section);

                SaveRegistrationData();

                if (registered)
                    Message("Student registered successfully!");
                else
                    Message("Section is full or registration was rejected. Check the waitlist.");
            }
            catch (Exception ex)
            {
                Message(ex.Message);
            }
        }

        private void DropStudent()
        {
            int studentId = ReadInt("Student ID: ");
            Student student = FindStudent(studentId);

            int sectionId = ReadInt("Section ID: ");
            Section section = FindSection(sectionId);

            if (student == null || section == null)
            {
                Message("Student or Section not found!");
                return;
            }

            bool found = false;

            for (int i = 0; i < _registrationService.EnrollmentCount; i++)
            {
                Enrollment enrollment = _registrationService.GetEnrollment(i);

                if (enrollment.Student.Id == studentId &&
                    enrollment.Section.Id == sectionId)
                {
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                Message("This student is not registered in this section!");
                return;
            }

            try
            {
                _registrationService.Drop(student, section);

                SaveRegistrationData();
                Message("Student dropped successfully!");
            }
            catch (Exception ex)
            {
                Message(ex.Message);
            }
        }

        private void ViewEnrollments()
        {
            Console.Clear();

            Console.WriteLine("========== ENROLLMENTS ==========");

            if (_registrationService.EnrollmentCount == 0)
                Console.WriteLine("No enrollments found.");

            for (int i = 0; i < _registrationService.EnrollmentCount; i++)
            {
                Console.WriteLine(
                    _registrationService.GetEnrollment(i) + "\n");
            }

            Pause();
        }

        // ================= Waitlist =================

        private void WaitlistMenu()
        {
            bool back = false;

            while (!back)
            {
                Console.Clear();

                Console.WriteLine("========== WAITLIST ==========");
                Console.WriteLine("1. Add Student to Waitlist");
                Console.WriteLine("2. Remove Student from Waitlist");
                Console.WriteLine("3. View Waitlist");
                Console.WriteLine("0. Back");

                int choice = ReadInt("Choose an option: ");

                switch (choice)
                {
                    case 1:
                        AddWaitlist();
                        break;
                    case 2:
                        RemoveWaitlist();
                        break;
                    case 3:
                        ViewWaitlist();
                        break;
                    case 0:
                        back = true;
                        break;
                    default:
                        Message("Invalid choice!");
                        break;
                }
            }
        }

        private void AddWaitlist()
        {
            Student student = FindStudent(ReadInt("Student ID: "));
            Section section = FindSection(ReadInt("Section ID: "));

            if (student == null || section == null)
            {
                Message("Student or Section not found!");
                return;
            }

            try
            {
                _registrationService.AddToWaitlist(student, section);

                SaveRegistrationData();
                Message("Waitlist operation completed.");
            }
            catch (Exception ex)
            {
                Message(ex.Message);
            }
        }

        private void RemoveWaitlist()
        {
            Student student = FindStudent(ReadInt("Student ID: "));
            Section section = FindSection(ReadInt("Section ID: "));

            if (student == null || section == null)
            {
                Message("Student or Section not found!");
                return;
            }

            try
            {
                _registrationService.RemoveFromWaitlist(student, section);

                SaveRegistrationData();
                Message("Waitlist removal operation completed.");
            }
            catch (Exception ex)
            {
                Message(ex.Message);
            }
        }

        private void ViewWaitlist()
        {
            Console.Clear();

            Console.WriteLine("========== WAITLIST ==========");

            if (_registrationService.WaitlistCount == 0)
                Console.WriteLine("Waitlist is empty.");

            for (int i = 0; i < _registrationService.WaitlistCount; i++)
            {
                Console.WriteLine(
                    _registrationService.GetWaitlistEntry(i) + "\n");
            }

            Pause();
        }

        // ================= Grading =================

        private void GradingMenu()
        {
            bool back = false;

            while (!back)
            {
                Console.Clear();

                Console.WriteLine("========== GRADING ==========");
                Console.WriteLine("1. Assign Grade");
                Console.WriteLine("2. View Grades");
                Console.WriteLine("3. Calculate GPA");
                Console.WriteLine("0. Back");

                int choice = ReadInt("Choose an option: ");

                switch (choice)
                {
                    case 1:
                        AssignGrade();
                        break;
                    case 2:
                        ViewGrades();
                        break;
                    case 3:
                        CalculateStudentGPA();
                        break;
                    case 0:
                        back = true;
                        break;
                    default:
                        Message("Invalid choice!");
                        break;
                }
            }
        }

        private void AssignGrade()
        {
            int id = ReadInt("Enrollment ID: ");

            Enrollment selected = null;

            for (int i = 0; i < _registrationService.EnrollmentCount; i++)
            {
                Enrollment enrollment = _registrationService.GetEnrollment(i);

                if (enrollment.Id == id)
                {
                    selected = enrollment;
                    break;
                }
            }

            if (selected == null)
            {
                Message("Enrollment not found!");
                return;
            }

            string input = ReadString("Enter Grade (A/B/C/D/F): ").ToUpper();

            if (input.Length != 1 ||
                "ABCDF".IndexOf(input[0]) < 0)
            {
                Message("Invalid grade!");
                return;
            }

            try
            {
                Grade grade = new Grade
                {
                    GradeLetter = input[0]
                };

                selected.AssignGrade(grade);

                SaveRegistrationData();
                Message("Grade assigned successfully!");
            }
            catch (Exception ex)
            {
                Message(ex.Message);
            }
        }

        private void ViewGrades()
        {
            Console.Clear();

            Console.WriteLine("========== GRADES ==========");

            bool found = false;

            for (int i = 0; i < _registrationService.EnrollmentCount; i++)
            {
                Enrollment enrollment = _registrationService.GetEnrollment(i);

                if (enrollment.Grade != null)
                {
                    found = true;

                    Console.WriteLine(
                        "Enrollment ID: " + enrollment.Id +
                        "\nStudent: " + enrollment.Student.Name +
                        "\nCourse: " + enrollment.Section.Course.Name +
                        "\nGrade: " + enrollment.Grade.GradeLetter);

                    Console.WriteLine("-------------------------");
                }
            }

            if (!found)
                Console.WriteLine("No grades assigned yet.");

            Pause();
        }

        // ================= Reports =================

        private void ReportsMenu()
        {
            bool back = false;

            while (!back)
            {
                Console.Clear();

                Console.WriteLine("========== REPORTS ==========");
                Console.WriteLine("1. Nearly Full Sections");
                Console.WriteLine("2. Students on Probation");
                Console.WriteLine("0. Back");

                int choice = ReadInt("Choose an option: ");

                switch (choice)
                {
                    case 1:
                        NearlyFullReport();
                        break;
                    case 2:
                        ProbationReport();
                        break;
                    case 0:
                        back = true;
                        break;
                    default:
                        Message("Invalid choice!");
                        break;
                }
            }
        }

        private void NearlyFullReport()
        {
            Console.Clear();

            Console.WriteLine(
                _reportService.GetNearlyFullSections(
                    _sections,
                    _registrationService));

            Pause();
        }

        private void ProbationReport()
        {
            Console.Clear();

            Console.WriteLine("========== STUDENTS ON PROBATION ==========");

            bool found = false;

            foreach (UndergraduateStudent student in _undergraduateStudents)
                ShowProbation(student, ref found);

            foreach (GraduateStudent student in _graduateStudents)
                ShowProbation(student, ref found);

            if (!found)
                Console.WriteLine("No students on probation.");

            Pause();
        }

        private void ShowProbation(Student student, ref bool found)
        {
            bool hasGrade = false;

            for (int i = 0; i < _registrationService.EnrollmentCount; i++)
            {
                Enrollment enrollment = _registrationService.GetEnrollment(i);

                if (enrollment.Student.Id == student.Id &&
                    enrollment.HasGrade)
                {
                    hasGrade = true;
                    break;
                }
            }

            if (!hasGrade)
                return;

            double gpa = _gpaCalculator.CalculateCumulativeGPA(
                student,
                _registrationService);

            if (_academicStanding.CheckStanding(gpa) == "Probation")
            {
                Console.WriteLine(
                    student.Name + " | GPA: " + gpa.ToString("F2"));

                found = true;
            }
        }

        // ================= Persistence =================

        private bool HasEnrollment(int studentId)
        {
            for (int i = 0; i < _registrationService.EnrollmentCount; i++)
            {
                if (_registrationService.GetEnrollment(i).Student.Id == studentId)
                    return true;
            }

            for (int i = 0; i < _registrationService.WaitlistCount; i++)
            {
                if (_registrationService.GetWaitlistEntry(i).Student.Id == studentId)
                    return true;
            }

            return false;
        }

        private void SaveRegistrationData()
        {
            _registrationService.SaveEnrollments(_store);
            _registrationService.SaveWaitlist(_store);
        }

        private void SaveAllData()
        {
            try
            {
                _store.Save("UndergraduateStudents.json", _undergraduateStudents);
                _store.Save("GraduateStudents.json", _graduateStudents);
                _store.Save("Instructors.json", _instructors);
                _store.Save("Courses.json", _courses);
                _store.Save("Terms.json", _terms);
                _store.Save("Sections.json", _sections);

                SaveRegistrationData();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error while saving data: " + ex.Message);
                Pause();
            }
        }

        // ================= Input Helpers =================

        private int ReadInt(string message)
        {
            int value;

            Console.Write(message);

            while (!int.TryParse(Console.ReadLine(), out value))
            {
                Console.Write("Please enter a valid number: ");
            }

            return value;
        }

        private int ReadPositiveInt(string message)
        {
            int value = ReadInt(message);

            while (value <= 0)
            {
                Console.Write("Please enter a positive number: ");
                value = ReadInt("");
            }

            return value;
        }

        private string ReadString(string message)
        {
            Console.Write(message);

            string value = Console.ReadLine();

            while (string.IsNullOrWhiteSpace(value))
            {
                Console.Write("This field is required. Try again: ");
                value = Console.ReadLine();
            }

            return value.Trim();
        }

        private string ReadValidEmail()
        {
            while (true)
            {
                string email = ReadString("Email: ");

                if (Person.ValidateEmail(email))
                    return email;

                Console.WriteLine(
                    "Invalid email format. Please enter a valid email.");
            }
        }

        private DateTime ReadDate(string message)
        {
            DateTime value;

            Console.Write(message);

            while (!DateTime.TryParse(Console.ReadLine(), out value))
            {
                Console.Write("Invalid date. Try again: ");
            }

            return value;
        }

        private TimeSpan ReadTime(string message)
        {
            TimeSpan value;

            Console.Write(message);

            while (!TimeSpan.TryParse(Console.ReadLine(), out value))
            {
                Console.Write("Invalid time. Try again: ");
            }

            return value;
        }

        private void Message(string message)
        {
            Console.WriteLine("\n" + message);
            Pause();
        }

        private void Pause()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}
