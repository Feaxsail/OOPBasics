using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPBasics
{
    class Student
    {
        public string name;
        public int age;
        public string group;
        public Student()
        {
            Console.WriteLine("Создадим объект Студента");
            name = "Неизвестно";
            age = 18;
            group = "Неизвестно";
        }
       
        public void PrintInfo()
        {
            Console.WriteLine($"Имя: {name}, Возраст: {age}, Группа: {age}");
        }

        public bool IsAdult()
        {
            return age >= 18;
        }
    }
}
