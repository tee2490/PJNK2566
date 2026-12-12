using System;
using System.Collections.Generic;
using System.Text;

namespace PJNK2566.Models
{
    public class Customer
    {
        public int No { get; set; }
        public Genders Gender { get; set; }
        public int Age { get; set; }
        public CustomerTypes Type { get; set; }
        public int Month { get; set; }

        public double Price => Type == CustomerTypes.Member ? 100 : 150;

        public double Discount => Age >= 20 ? 0 :
                                  Age >= 10 ? Price * 0.05 :
                                              Price * 0.10;

        public double Net => Price - Discount;
    }

    public enum Genders
    {
        Male,
        Female
    }

    public enum CustomerTypes
    {
        Member,
        General
    }

    public class Theatre
    {
        public int Id { get; set; }
        public List<Customer> Customers { get; set; } = new List<Customer>();

        public int CountMale => Customers.Count(c => c.Gender == Genders.Male);

        public int CountFemale => Customers.Count(c => c.Gender == Genders.Female);

        public int CountMember => Customers.Count(c => c.Type == CustomerTypes.Member);

        public int CountGeneral => Customers.Count(c => c.Type == CustomerTypes.General);

        public int MaxMonth => Customers
            .GroupBy(c => c.Month)
            .MaxBy(g => g.Count()).Key;

        public int MaxCount => Customers
            .GroupBy(c => c.Month)
            .Max(g => g.Count());

        public int MinMonth => Customers
            .GroupBy(c => c.Month)
            .MinBy(g => g.Count()).Key;

        public int MinCount => Customers
            .GroupBy(c => c.Month)
            .Min(g => g.Count());

        public double AverageAge => Customers.Average(c => c.Age);
    }

}
