using Linq_Group_Join;
List<Classes> classes = new List<Classes>();
classes.Add(new Classes() { ClassId = 1, ClassName = "Matematik"});
classes.Add(new Classes() { ClassId = 2, ClassName = "Türkçe"});
classes.Add(new Classes() { ClassId = 3, ClassName = "Kimya"});

List<Students> students = new List<Students>();
students.Add(new Students() {StudentId = 1, StudentName = "Ali", ClassId = 1});
students.Add(new Students() {StudentId = 2, StudentName = "Ayşe", ClassId = 2});
students.Add(new Students() {StudentId = 3, StudentName = "Mehmet", ClassId = 1});
students.Add(new Students() {StudentId = 4, StudentName = "Fatma", ClassId = 3});
students.Add(new Students() {StudentId = 5, StudentName = "Ahmet", ClassId = 2});

var studentClasses = from c in classes
                     join s in students
                     on c.ClassId equals s.ClassId into studentGroup
                     select new
                     {
                         className = c.ClassName,
                         student = studentGroup
                     };
foreach (var item in studentClasses)
{
    Console.WriteLine($"Sınıf : {item.className}");
    foreach (var student in item.student)
    {
        Console.WriteLine($" - {student.StudentName}");
    }
}