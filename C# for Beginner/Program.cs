using System.Xml.Linq;

string studentName = "Aung Aung";
int rollNumber = 12;
double gpa = 3.85;
char section = 'A';
bool isScholarshipStudent = true;
string userName = Console.ReadLine();
int age = int.Parse(Console.ReadLine());

Console.WriteLine("--- Student Info ---");
Console.WriteLine("Name: " + studentName);
Console.WriteLine("Roll No: " + rollNumber);
Console.WriteLine("GPA: " + gpa);
Console.WriteLine("Section: " + section);
Console.WriteLine("Scholarship: " + isScholarshipStudent);
Console.WriteLine($"hello {userName}");
Console.WriteLine($"age {age}");
