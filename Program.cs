using System;
using System.IO;
using System.Linq;

class Program
{
   public static void Main()
    {
        // This object handles the main student record tasks.
        StudentManager manager = new StudentManager();
        int choice;

        // The menu keeps running until the user chooses to quit.
        do
        {
            Console.WriteLine("\n===== Student Grading System =====");
            Console.WriteLine("1. Create Student Record");
            Console.WriteLine("2. Enter Marks");
            Console.WriteLine("3. Update All Marks");
            Console.WriteLine("4. Update Single Subject Mark");
            Console.WriteLine("5. View Record");
            Console.WriteLine("6. Quit");
            Console.Write("Enter choice: ");

            // This checks that the user enters a number for the menu.
            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Invalid input. Please enter a number.");
                choice = 0;
                continue;
            }

            // The selected option decides which method will run.
            switch (choice)
            {
                case 1:
                    manager.CreateRecord();
                    break;

                case 2:
                    manager.EnterMarks(false);
                    break;

                case 3:
                    manager.EnterMarks(true);
                    break;

                case 4:
                    manager.UpdateSingleSubjectMark();
                    break;

                case 5:
                    manager.ViewRecord();
                    break;

                case 6:
                    Console.WriteLine("Exiting program...");
                    break;

                default:
                    Console.WriteLine("Invalid choice. Please select from 1 to 6.");
                    break;
            }

        } while (choice != 6);
    }
}

class Student
{
    // These values store the main details for one student.
    public string StudentID { get; }
    public string Name { get; }

    public Student(string studentID, string name)
    {
        StudentID = studentID;
        Name = name;
    }

    // This formats the student details before saving them to the file.
    public string GetStudentDetails()
    {
        return
            "===== Student Record =====\n" +
            $"Student ID: {StudentID}\n" +
            $"Name: {Name}\n";
    }
}

class MarkAttempt
{
    // This class stores the marks and result for one attempt.
    public int[] Marks { get; }
    public double Average { get; }
    public string Result { get; }
    public string AttemptType { get; }
    public DateTime DateRecorded { get; }

    public MarkAttempt(int[] marks, string attemptType)
    {
        Marks = marks;
        AttemptType = attemptType;

        // The average is calculated from the six marks.
        Average = marks.Average();

        // The student passes if the average is 40 or above.
        Result = Average >= 40 ? "Student has passed" : "Student has failed";

        // This records when the attempt was added.
        DateRecorded = DateTime.Now;
    }

    // This prepares the attempt details so they can be added neatly to the file.
    public string GetAttemptDetails()
    {
        return
            $"\n----- {AttemptType} -----\n" +
            $"Date Recorded: {DateRecorded:dd/MM/yyyy HH:mm}\n" +
            $"Marks: {string.Join(", ", Marks)}\n" +
            $"Average: {Average:F2}\n" +
            $"Result: {Result}\n";
    }
}

class StudentManager
{
    private readonly Random random = new Random();
    private readonly string folderName = "StudentRecords";

    public StudentManager()
    {
        // All student text files are kept inside this folder.
        Directory.CreateDirectory(folderName);
    }

    public void CreateRecord()
    {
        // The name is entered first, then the ID is generated after confirmation.
        string name = ReadRequiredText("Enter student name: ");

        Console.Write($"Create record for {name}? Y/N: ");
        string confirm = Console.ReadLine()?.ToUpper() ?? "";

        // This lets the user cancel before the file is created.
        if (confirm != "Y")
        {
            Console.WriteLine("Record creation cancelled.");
            return;
        }

        string studentID = GenerateUniqueStudentID();
        Student student = new Student(studentID, name);
        string filePath = GetFilePath(studentID);

        try
        {
            // A new text file is created for the student.
            File.WriteAllText(filePath, student.GetStudentDetails());

            Console.WriteLine("\nStudent record created successfully.");
            Console.WriteLine($"Generated Student ID: {studentID}");
        }
        catch
        {
            Console.WriteLine("An error occurred while creating the student record.");
        }
    }

    public void EnterMarks(bool isUpdate)
    {
        // The student ID is checked before looking for the record.
        string studentID = ReadStudentID();
        string filePath = GetFilePath(studentID);

        if (!File.Exists(filePath))
        {
            Console.WriteLine("Record not found.");
            return;
        }

        int[] marks = new int[6];

        // The program asks for six marks, one at a time.
        for (int i = 0; i < marks.Length; i++)
        {
            marks[i] = ReadValidMark(i + 1);
        }

        // This shows whether it is the first entry or an updated attempt.
        string attemptType = isUpdate ? "Updated Marks Attempt" : "Initial Marks Entry";

        MarkAttempt attempt = new MarkAttempt(marks, attemptType);

        try
        {
            // Append is used so old attempts stay in the record as history.
            File.AppendAllText(filePath, attempt.GetAttemptDetails());

            Console.WriteLine("\nMarks saved successfully.");
            Console.WriteLine($"Average: {attempt.Average:F2}");
            Console.WriteLine($"Result: {attempt.Result}");
        }
        catch
        {
            Console.WriteLine("An error occurred while saving the marks.");
        }
    }

    public void UpdateSingleSubjectMark()
    {
        string studentID = ReadStudentID();
        string filePath = GetFilePath(studentID);

        if (!File.Exists(filePath))
        {
            Console.WriteLine("Record not found.");
            return;
        }

        try
        {
            string[] lines = File.ReadAllLines(filePath);

            // This gets the latest marks line from the student record.
            string lastMarksLine = lines.LastOrDefault(line => line.StartsWith("Marks:"));

            if (lastMarksLine == null)
            {
                Console.WriteLine("No marks found to update.");
                return;
            }

            int[] marks = lastMarksLine
                .Split(':')[1]
                .Split(',')
                .Select(mark => int.Parse(mark.Trim()))
                .ToArray();

            Console.WriteLine("\nCurrent Marks:");

            for (int i = 0; i < marks.Length; i++)
            {
                Console.WriteLine($"{i + 1}. Subject {i + 1}: {marks[i]}");
            }

            int subjectChoice;

            do
            {
                Console.Write("Enter subject number to update (1-6): ");
            }
            while (!int.TryParse(Console.ReadLine(), out subjectChoice) ||
                   subjectChoice < 1 ||
                   subjectChoice > 6);

            // Only the selected subject mark is changed.
            marks[subjectChoice - 1] = ReadValidMark(subjectChoice);

            MarkAttempt attempt = new MarkAttempt(marks, "Single Subject Update");

            // The updated attempt is added without deleting the previous attempts.
            File.AppendAllText(filePath, attempt.GetAttemptDetails());

            Console.WriteLine("\nMarks updated successfully.");
            Console.WriteLine($"New Average: {attempt.Average:F2}");
            Console.WriteLine($"Result: {attempt.Result}");
        }
        catch
        {
            Console.WriteLine("An error occurred while updating marks.");
        }
    }

    public void ViewRecord()
    {
        // The ID is used to find the correct student text file.
        string studentID = ReadStudentID();
        string filePath = GetFilePath(studentID);

        if (!File.Exists(filePath))
        {
            Console.WriteLine("Record not found.");
            return;
        }

        try
        {
            // This displays everything saved in the student record.
            Console.WriteLine("\n===== Full Student Record =====");
            Console.WriteLine(File.ReadAllText(filePath));
        }
        catch
        {
            Console.WriteLine("An error occurred while reading the student record.");
        }
    }

    private string GenerateUniqueStudentID()
    {
        string studentID;

        do
        {
            // This creates a random 8-digit student number.
            studentID = random.Next(10000000, 100000000).ToString();
        }
        while (File.Exists(GetFilePath(studentID)));

        return studentID;
    }

    private string ReadStudentID()
    {
        string studentID;

        do
        {
            Console.Write("Enter 8-digit student ID: ");
            studentID = Console.ReadLine() ?? "";

            // The student ID must contain exactly 8 numbers.
            if (!IsValidStudentID(studentID))
            {
                Console.WriteLine("Invalid student ID. It must be exactly 8 digits.");
            }

        } while (!IsValidStudentID(studentID));

        return studentID;
    }

    private int ReadValidMark(int markNumber)
    {
        int mark;

        while (true)
        {
            Console.Write($"Enter mark {markNumber}: ");

            // Marks must be whole numbers between 0 and 100.
            if (int.TryParse(Console.ReadLine(), out mark) && mark >= 0 && mark <= 100)
            {
                return mark;
            }

            Console.WriteLine("Invalid mark. Please enter a number between 0 and 100.");
        }
    }

    private string ReadRequiredText(string message)
    {
        string input;

        do
        {
            Console.Write(message);
            input = Console.ReadLine() ?? "";

            // This stops the user from saving an empty student name.
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("This field cannot be empty.");
            }

        } while (string.IsNullOrWhiteSpace(input));

        return input;
    }

    private bool IsValidStudentID(string studentID)
    {
        // This checks that the ID has exactly 8 digits.
        return studentID.Length == 8 && studentID.All(char.IsDigit);
    }

    private string GetFilePath(string studentID)
    {
        // This builds the full file path for the student's text file.
        return Path.Combine(folderName, studentID + ".txt");
    }
}