using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace method_creation
{
    public class Student
    {
        long sno;
        string sname;
        public void SetValues()
        {
            sno = 122010309003;
            sname = "chandu";
        }
        public void DisplayValues()
        {
            Console.WriteLine("Student Regedtration Numbers:" + sno);
            Console.WriteLine("Student Name:" + sname);

        }
        static void Main(string[] args)
        {
            Student s = new Student();
            s.SetValues();
            s.DisplayValues();
            Console.ReadLine();
        }
    }
}
