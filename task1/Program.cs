// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");
using task1;
Person person = new Person();
person.Greet();

Student student = new Student();
student.SetAge(21);
student.Greet();
student.ShowAge();
student.Study();

Teacher teacher = new Teacher();
teacher.Greet();
teacher.Explain();