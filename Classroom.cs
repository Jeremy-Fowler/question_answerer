using question_answerer.Models;

namespace question_answerer;

public class Classroom
{
  private readonly List<Student> Students = [];

  public Classroom(string[] studentNames)
  {
    foreach (string name in studentNames) Students.Add(new Student(name));
    while (true)
    {
      Student student = ChooseStudent();
      Console.Clear();
      Console.WriteLine($"Answer the question, {student.Name}.");
      Console.ReadKey();
      student.HasAnswered = true;
    }
  }

  private Student ChooseStudent()
  {
    if (Students.All(student => student.HasAnswered)) Students.ForEach(student => student.HasAnswered = false);
    List<Student> students = Students.FindAll(student => !student.HasAnswered);
    int studentIndex = new Random().Next(students.Count);
    return students[studentIndex];
  }
}
