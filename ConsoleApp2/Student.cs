using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
	internal class Student : IComparable<Student>
	{
		public Student(int id, string? name, int age)
		{
			Id = id;
			Name = name;
			Age = age;
		}

		public int Id { get; set; }
		public string? Name { get; set; }
		public int Age { get; set; }

		public int CompareTo(Student? std02)
		{
			//if(this.Id < std02.Id)
			//	return -1;
			//else if( this.Id > std02.Id)
			//	return 1;
			//else
			//	return 0;

			return Id.CompareTo(std02.Id);
		}

		public override string ToString()
		{
			return  $"{Id} {Name} {Age}";
		}

		public override int GetHashCode()
		{
			return HashCode.Combine(Id,Name);
		}
	}
}
