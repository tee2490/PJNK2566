using PJNK2566.Models;

namespace PJNK2566.Services
{
    public class TheatreService : ITheatreService
    {
        public List<Theatre> Theatres = new List<Theatre>();
        public Random Rnd = new Random();

        public void Mock()
        {
            Theatres.Clear();

            int n = Rnd.Next(2, 6);

            for (int i = 1; i <= n; i++)
            {
                var theatre = new Theatre { Id = i };

                int m = Rnd.Next(10, 21);

                for (int j = 1; j <= m; j++)
                {
                    theatre.Customers.Add(new Customer
                    {
                        No = j,
                        Gender = (Genders)Rnd.Next(2),
                        Age = Rnd.Next(3, 101),
                        Type = (CustomerTypes)Rnd.Next(2),
                        Month = Rnd.Next(1, 13)
                    });
                }

                Theatres.Add(theatre);
            }
        }

        public void Display()
        {
            Console.WriteLine($"Number of Theatre : {Theatres.Count}");

            foreach (var t in Theatres)
            {
                Console.WriteLine($"\nTheatre : No {t.Id}");
                Console.WriteLine(new string('-', 75));

                Console.WriteLine($"{"No",4} {"Gender",8} {"Age",5} " +
                                  $"{"Type",10} {"Month",6} {"Price",10} " +
                                  $"{"Discount",10} {"Net",10}");

                Console.WriteLine(new string('-', 75));

                foreach (var c in t.Customers)
                {
                    Console.WriteLine($"{c.No,4} {c.Gender,8} {c.Age,5} " +
                                      $"{c.Type,10} {c.Month,6} {c.Price,10:N0} " +
                                      $"{c.Discount,10:N2} {c.Net,10:N2}");
                }

                Console.WriteLine(new string('-', 75));

                Console.WriteLine($"Count Male = {t.CountMale}");
                Console.WriteLine($"Count Female = {t.CountFemale}");
                Console.WriteLine($"Count Member = {t.CountMember}");
                Console.WriteLine($"Count General = {t.CountGeneral}");

                Console.WriteLine($"MAX : Month = {t.MaxMonth}, Number = {t.MaxCount}");
                Console.WriteLine($"MIN : Month = {t.MinMonth}, Number = {t.MinCount}");

                Console.WriteLine($"Average Age = {t.AverageAge:N2}");

                Console.WriteLine(new string('=', 75));
            }
        }

        public void Report()
        {
            var customers = Theatres.SelectMany(t => t.Customers);

            Console.WriteLine("\nReport of each Quarter");

            Console.WriteLine($"{"Month Range",-20} {"SUM NET",12} " +
                              $"{"Member",10} {"General",10} {"Count All",10}");

            for (int i = 1; i <= 12; i += 3)
            {
                var items = customers
                    .Where(c => c.Month >= i && c.Month <= i + 2);

                var sum = items.Sum(c => c.Net);
                var member = items.Count(c => c.Type == CustomerTypes.Member);
                var general = items.Count(c => c.Type == CustomerTypes.General);
                var all = items.Count();

                var range = $"Month {i}-{i + 2} (Q{i / 3 + 1})";

                Console.WriteLine($"{range,-20} {sum,12:N2} " +
                                  $"{member,10} {general,10} {all,10}");
            }
        }
    }
}