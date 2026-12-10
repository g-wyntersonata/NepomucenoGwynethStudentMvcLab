using StudentMvcLab.Models;

namespace StudentMvcLab.Data
{
    public static class DbSeeder
    {
        public static void Seed(AppDbContext context)
        {
            // Stop if the database already has data.
            if (context.Departments.Any() || context.Students.Any())
            {
                return;
            }

            var cs = new Department { Name = "Computer Science" };
            var it = new Department { Name = "Information Technology" };
            var math = new Department { Name = "Mathematics" };
            context.Departments.AddRange(cs, it, math);
            context.SaveChanges();

            var adet = new Course { Title = "ADET", DepartmentId = cs.Id };
            var oop = new Course { Title = "OOP", DepartmentId = cs.Id };
            var dbms = new Course { Title = "Database Management Systems", DepartmentId = it.Id };
            var web = new Course { Title = "Web Systems and Technologies", DepartmentId = it.Id };
            var discrete = new Course { Title = "Discrete Mathematics", DepartmentId = math.Id };
            var stats = new Course { Title = "Statistics and Probability", DepartmentId = math.Id };
            context.Courses.AddRange(adet, oop, dbms, web, discrete, stats);

            var ana = new Student { Name = "Ana Reyes", Age = 20, Course = "BSCS" };
            var mark = new Student { Name = "Mark Santos", Age = 21, Course = "BSIT" };
            var joy = new Student { Name = "Joy Cruz", Age = 20, Course = "BSCS" };
            var leo = new Student { Name = "Leo Garcia", Age = 22, Course = "BSIT" };
            var mia = new Student { Name = "Mia Bautista", Age = 19, Course = "BSCS" };
            context.Students.AddRange(ana, mark, joy, leo, mia);
            context.SaveChanges();

            // Two courses per student.
            context.Enrollments.AddRange(
                new Enrollment { StudentId = ana.Id, CourseId = oop.Id },
                new Enrollment { StudentId = ana.Id, CourseId = dbms.Id },
                new Enrollment { StudentId = mark.Id, CourseId = adet.Id },
                new Enrollment { StudentId = mark.Id, CourseId = web.Id },
                new Enrollment { StudentId = joy.Id, CourseId = dbms.Id },
                new Enrollment { StudentId = joy.Id, CourseId = discrete.Id },
                new Enrollment { StudentId = leo.Id, CourseId = web.Id },
                new Enrollment { StudentId = leo.Id, CourseId = stats.Id },
                new Enrollment { StudentId = mia.Id, CourseId = oop.Id },
                new Enrollment { StudentId = mia.Id, CourseId = discrete.Id });
            context.SaveChanges();
        }
    }
}
