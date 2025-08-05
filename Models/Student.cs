namespace question_answerer.Models;

public class Student
{
  public bool HasAnswered { get; set; }
  public string Name { get; set; }

  public Student(string name)
  {
    Name = name;
  }
}