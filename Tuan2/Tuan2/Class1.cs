using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tuan2
{
    using System;

        class Student
        {
            private int id;
            private string name;
            private int age;


        //PROPERTY 

        public int Id { get => id; set => id = value; }
        public string Name { get => name; set => name = value; }
        public int Age { get => age; set => age = value; }
      


        //CONSTRUCTOR
       

        public Student(int id, string name, int age)
        {
            this.id = id;
            this.name = name;
            this.age = age;
        }


        //METHOD
            public void Xuat()
            {
                Console.WriteLine($"ID: {id} | Ten: {name} | Tuoi: {age}");
            }
        }

    }

