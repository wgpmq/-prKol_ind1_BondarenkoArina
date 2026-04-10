using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad2
{
    internal class Gets
    {
        public string Surname { get; set; } = "";
        public string Name { get; set; } = "";
        public string Otchecstvo { get; set; } = "";
        public string Gender { get; set; } = "";
        public int Age { get; set; }
        public double Salary { get; set; }

        public override string ToString()
        {
            return $"{Surname} {Name} {Otchecstvo} Пол: {Gender} Возвраст: {Age} Зарплата: {Salary}";
        }

    }
}
