using CollectionsApp.Models;

Student ana = new Student(101, "Ana Lopez", 20, "Computer Science");
Student luis = new Student(102, "Luis Perez", 22, "Mathematics");
Student sara = new Student(103, "Sara Kim", 21, "Physics");
Student omar = new Student(104, "Omar Diaz", 23, "Engineering");
Student mia = new Student(105, "Mia Chen", 19, "Biology");

Console.WriteLine("=== List ===");
List<Student> students = new List<Student>();
students.Add(ana);
students.Add(luis);
students.AddRange(new[] { sara, omar });
students.Insert(1, mia);

Console.WriteLine($"Student count: {students.Count}");
Console.WriteLine($"First student: {students[0]}");
PrintStudents(students);

Student? match = students.Find(s => s.Major == "Computer Science");
if (match != null)
{
    Console.WriteLine($"Computer Science student: {match}");
}

bool hasEngineering = students.Exists(s => s.Major == "Engineering");
Console.WriteLine($"Has an Engineering student: {hasEngineering}");

Console.WriteLine("Age 21 or older:");
PrintStudents(students.FindAll(s => s.Age >= 21));

Console.WriteLine("Age 22 or older:");
PrintStudents(students.FindAll(s => s.Age >= 22));

Console.WriteLine("Youngest to oldest:");
List<Student> sorted = students.OrderBy(s => s.Age).ToList();
PrintStudents(sorted);

int biologyRemoved = students.RemoveAll(s => s.Major == "Biology");
Console.WriteLine($"Biology students removed: {biologyRemoved}");
students.RemoveAt(0);
students.RemoveAll(s => s.Major == "Mathematics");
Console.WriteLine("Students left in the list:");
PrintStudents(students);
students.Clear();
Console.WriteLine($"List count after clearing: {students.Count}");

Console.WriteLine("\n=== Queue ===");
// The first student to arrive registers first.
Queue<Student> waiting = new Queue<Student>();
waiting.Enqueue(ana);
waiting.Enqueue(luis);
waiting.Enqueue(sara);
waiting.Enqueue(omar);
waiting.Enqueue(mia);

Console.WriteLine($"Waiting: {waiting.Count}");
Console.WriteLine($"First in line: {waiting.Peek()}");
Console.WriteLine($"Registered: {waiting.Dequeue()}");
Console.WriteLine($"Registered: {waiting.Dequeue()}");

if (waiting.TryPeek(out Student? next))
{
    Console.WriteLine($"Next in line: {next}");
}

Console.WriteLine($"Sara is waiting: {waiting.Contains(sara)}");
Student[] snapshot = waiting.ToArray();
Console.WriteLine("Still in line:");
PrintStudents(snapshot);
Console.WriteLine($"Waiting after copying: {waiting.Count}");

while (waiting.TryDequeue(out Student? current))
{
    Console.WriteLine($"Registered: {current}");
}
Console.WriteLine($"Waiting after registration: {waiting.Count}");

Console.WriteLine("\n=== Stack ===");
// The last profile opened is the first one removed.
Stack<Student> history = new Stack<Student>();
history.Push(ana);
history.Push(luis);
history.Push(sara);
history.Push(omar);

Console.WriteLine($"Profiles viewed: {history.Count}");
Console.WriteLine($"Most recent: {history.Peek()}");
Console.WriteLine($"Omar is in history: {history.Contains(omar)}");
Console.WriteLine("Newest to oldest:");
PrintStudents(history.ToArray());

Console.WriteLine($"Removed: {history.Pop()}");
Console.WriteLine($"Removed: {history.Pop()}");
if (history.TryPeek(out Student? top))
{
    Console.WriteLine($"New top: {top}");
}

while (history.TryPop(out Student? previous))
{
    Console.WriteLine($"Removed: {previous}");
}
Console.WriteLine($"Profiles left: {history.Count}");

Console.WriteLine("\n=== Dictionary ===");
Dictionary<int, Student> byId = new Dictionary<int, Student>();
byId.Add(ana.Id, ana);
byId.Add(luis.Id, luis);
byId[sara.Id] = sara;

Student duplicate = new Student(102, "Alex Novak", 20, "History");
if (!byId.TryAdd(duplicate.Id, duplicate))
{
    Console.WriteLine($"ID {duplicate.Id} is already in use.");
}

if (byId.TryGetValue(102, out Student? found))
{
    Console.WriteLine($"Student with ID 102: {found}");
}

Console.WriteLine($"Has ID 101: {byId.ContainsKey(101)}");
Console.WriteLine($"Contains Ana: {byId.ContainsValue(ana)}");
Console.WriteLine("Student IDs:");
foreach (int id in byId.Keys)
{
    Console.WriteLine(id);
}
Console.WriteLine("All students:");
PrintStudents(byId.Values);

// Replace the record because the student properties are read-only.
byId[103] = new Student(103, "Sara Kim", 22, "Data Science");
Console.WriteLine($"Updated: {byId[103]}");

if (!byId.TryGetValue(999, out Student? missing))
{
    Console.WriteLine("No student found with ID 999.");
}

if (byId.Remove(102))
{
    Console.WriteLine("Removed ID 102.");
}

foreach (KeyValuePair<int, Student> pair in byId)
{
    Console.WriteLine($"{pair.Key} - {pair.Value.FullName}");
}
byId.Clear();
Console.WriteLine($"Dictionary count after clearing: {byId.Count}");

static void PrintStudents(IEnumerable<Student> students)
{
    foreach (Student student in students)
    {
        Console.WriteLine(student);
    }
}
