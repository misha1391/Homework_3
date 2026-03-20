namespace Homework_3
{
    class Student
    {
        string name;
        int age;
        string group;
        double averageGrade = 0.0; // penetration XD
        public Student(string name, int age, string group)
        {
            SetName(name);
            SetAge(age);
            SetGroup(group);
        }
        public void SetName(string name)
        {
            if (name.Length < 3) Console.WriteLine("Вы не можете задать имя, длиной меньши чем 3!");
            else this.name = name;
        }
        public void SetAge(int age)
        { 
            if (age < 0) Console.WriteLine("Вы не можете задать отрицательное количество лет!");
            else if (age > 110) Console.WriteLine("Вы не можете задать такое огромное количество лет!");
            else this.age = age;
        }
        public void SetGroup(string group) 
        { 
            if (group == "")
            {
                Console.WriteLine("Вы не можете задать пустую группу!");
            }
            else this.group = group;
        }
        public string GetName() { return name; }
        public int GetAge() { return age; }
        public string GetGroup() { return group; }
        public double GetAverageGrade() { return averageGrade; }
        public void Study(int hours)
        {
            averageGrade += 0.1*(hours/10);
            if (averageGrade > 5) averageGrade = 5;
        }
        public void SkipClass(int amount)
        {
            averageGrade -= 0.2*amount;
            if (averageGrade < 0) averageGrade = 0;
        }
        public void ShowInfo()
        {
            Console.WriteLine("==============================");
            Console.WriteLine($"Ученик: {GetName()}");
            Console.WriteLine($"Годиков: {GetAge()}");
            Console.WriteLine($"Группа: {GetGroup()}");
            Console.WriteLine($"Средняя оценка: {GetAverageGrade()}");
            Console.WriteLine("==============================");
        }
        public bool HasScollarship()
        {
            return averageGrade >= 4.0;
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            var stud = new Student("misha", 16, "ШС-П411");
            stud.Study(512);
            stud.ShowInfo();
        }
    }
}