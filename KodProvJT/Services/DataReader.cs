using KodProvJT.Models;

namespace KodProvJT.Services
{
    public class DataReader
    {
        private static string _csvFile;

        public DataReader(IWebHostEnvironment env)
        {
            _csvFile = Path.Combine(env.ContentRootPath, "Data", "csvdata.csv");
        }

        public List<Person> Read(int? limit)
        {
            List<Person> people = new List<Person>();

            var lines = File.ReadAllLines(_csvFile);
                
            for (int i = 1; i < lines.Length; i++)
            {
                if (limit != null)
                {
                    if (people.Count == limit)
                    {
                        break;
                    }
                }

                var line = lines[i];

                var column = line.Split(',');

                var person = new Person
                {
                    Id = int.Parse(column[0]),
                    Name = column[1],
                    Age = int.Parse(column[2]),
                    Email = column[3]
                };
                people.Add(person);
            }

            return people;
        }
    }
}
