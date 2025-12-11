using System;

public enum EmploymentStatus
{
    Active,
    OnLeave,
    Terminated
}

public class Employee
{
    public string Name { get; set; }
    public DateTime? HireDate { get; set; }
    public EmploymentStatus Status { get; set; }

    public int GetYearsWorked()
    {
        if (!HireDate.HasValue)
            return -1;

        DateTime currentDate = DateTime.Now;
        int years = currentDate.Year - HireDate.Value.Year;

        if (currentDate.Month < HireDate.Value.Month ||
            (currentDate.Month == HireDate.Value.Month && currentDate.Day < HireDate.Value.Day))
        {
            years--;
        }

        return years;
    }

    public override string ToString()
    {
        string hireInfo = HireDate.HasValue ?
            $"стаж: {GetYearsWorked()} лет" :
            "стаж: не указан";

        return $"{Name}, статус: {Status}, {hireInfo}";
    }
}

class Program
{
    static void Main()
    {
        var emp = new Employee
        {
            Name = "Пётр",
            HireDate = new DateTime(2020, 3, 15),
            Status = EmploymentStatus.Active
        };

        Console.WriteLine(emp.GetYearsWorked());

        emp.HireDate = null;
        Console.WriteLine(emp.GetYearsWorked());
        Console.WriteLine(emp);

        Console.ReadLine();
    }
}