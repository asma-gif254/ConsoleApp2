using ConsoleApp2.Helper;
using System.Runtime.CompilerServices;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
			// all practice 
			
			//List<int> numbers = new List<int>() ;
			//numbers= new() { 10,20,30} ;
			//numbers = [1,2,3] ;
			//numbers = new(100) ;

			//List<int> numbers= new List<int>();
			//numbers.Add(1);
			//numbers.Add(2);
			//numbers.Add(3);
			//numbers.AddRange([4,5]);

			//ConsoleHelper.PrintList("Numbers",numbers);
			////Console.WriteLine($"First Elemnt = {numbers[0]}");
			////Console.WriteLine($"Last Elemnt = {numbers[^1]}");

			//numbers.Insert(2, 20);

			////ConsoleHelper.PrintList("After add number 20", numbers);
			//numbers.RemoveAt(0);
			////ConsoleHelper.PrintList("After remoive index 0", numbers);
			////Console.WriteLine($"Contain {numbers.Contains(30)}");

			//Console.WriteLine($"Index of 3: {numbers.IndexOf(3)}");



			//List<int> numbers = [5, 2, 6, 9, 8, 7, 3, 1, 4];
			//ConsoleHelper.PrintList("Numbers", numbers);
			//Console.WriteLine(numbers.Find(n=>n>5));
			////Console.WriteLine(numbers.Exists(n => n > 5));

			////numbers.Sort();
			////ConsoleHelper.PrintList("after sort", numbers);

			//numbers.RemoveAll(n => n < 3);

			//ConsoleHelper.PrintList("after remove", numbers);

			//SortedList<string,int> marks= new SortedList<string, int>()
			//{
			//	["Mohamed"]=50,
			//	["Laila"]=80,
			//	["Ali"]=60,
			//	["Basem"]=40
			//};

			//marks.Add("omar",90);

			//marks.Remove("Laila");
			//Console.WriteLine(marks["Laila"]);//not safe

			//if(marks.ContainsKey("Laila"))
			//	Console.WriteLine(marks["Laila"]);
			//else
			//	Console.WriteLine("Not found");

			//if(marks.TryGetValue("Laila", out int mark))
			//	Console.WriteLine($"Marks of Laila {mark}");



			//foreach (var item in marks.Keys)
			//{
			//	Console.WriteLine(item);
			//}

			//Console.WriteLine(marks.Keys[0]);
			//Console.WriteLine(marks.Values[0]);



			//SortedList<Student,int> marks= new SortedList<Student,int>();
			//var std01 = new Student(10, "mariam", 25);
			//marks[std01] = 50;

			//var std02 = new Student(20, "ali", 30);
			//marks[std02] = 90;


			//foreach (var mark in  marks)
			//	Console.WriteLine(mark);



			//Dictionary<int, string> Student= new Dictionary<int, string>(5)
			//{
			//	[101]="Ali",
			//	[102]="Laila",
			//	[103]="Menna",
			//	[109] ="Youssef"
			//};

			//foreach(var std in Student.Values)
			//	Console.WriteLine(std);




			//Student[102] = "Samaa";
			///indxer for add or update 
			//Student.Add(103, "ahmed");//using for add only

			//bool result = Student.TryAdd(103, "amr");
			//Console.WriteLine(result);
			//foreach (var s in Student.Keys)
			//	Console.WriteLine(s);

			//Console.WriteLine(Student[104]);
			//Console.WriteLine(Student.ContainsKey(104));

			//Console.WriteLine(Student.GetValueOrDefault(999,"not found"));

			


			HashSet<int> set = [1, 2, 3, 5, 1, 3, 6];

			//bool result01=set.Add(4);
			//Console.WriteLine(result01);

			//bool result02 = set.Add(4);
			//Console.WriteLine(result02);

			//ConsoleHelper.PrintHashSet("set", set);

			//Console.WriteLine(set.Contains(30));

			//List<int> numbers = [1, 2, 6, 5, 5, 4, 9, 3, 1];
			//List<int> uniquenumbers = numbers.ToHashSet().ToList();



			

			
			//HashSet<int> setB = [3, 4, 5, 6];

			//HashSet<int> newUnion= new HashSet<int>(setA);

			//newUnion.UnionWith(setB);
			//ConsoleHelper.PrintHashSet("Union", newUnion);

			//HashSet<int> newIntersect = new HashSet<int>(setA);

			//newIntersect.IntersectWith(setB);
			//ConsoleHelper.PrintHashSet("Union", newIntersect);

			//HashSet<int> newExcept = new HashSet<int>(setA);

			//newExcept.SymmetricExceptWith(setB);
			//ConsoleHelper.PrintHashSet("Exceppt", newExcept);

			HashSet<int> setA = [1, 2, 3, 4];

			var newSet= new HashSet<int>() { 3,4,2,1,5};
			Console.WriteLine(newSet.IsProperSupersetOf(setA));


		
		}
	}
}
