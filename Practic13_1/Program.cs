using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practic13_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee Inna = new Employee("Инна Пылесосовна", "Уборщица", 20000, "01.05.2023");
            Manager  Pavel = new Manager("Павел Григорьев", "Менеджер", 76000, "01.03.2022", 2);
            Developer Gleb = new Developer("Глеб Борисович", "Разработчик", 130000, "27.10.2024", "C#");
            Director Ivan = new Director("Иван Натанович", "CEO", 76000, "01.01.2022", "Разработка десктопного ПО");

            Ivan.AcceptBudget();
            Boris.HoldMeeting();
            Gleb.WriteCode();
            Gleb.WriteCode();
            Gleb.WriteCode();

        }
    }
}
