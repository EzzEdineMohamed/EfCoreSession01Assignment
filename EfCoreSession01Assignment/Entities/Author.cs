using System;
using System.Collections.Generic;
using System.Text;

namespace EfCoreSession01Assignment.Entities
{
    public class Author
    {

        public int id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Bio { get; set; }
        public DateOnly DOB { get; set; }
        public ICollection<Book> Book { get; set; } = new List<Book>();
    }
}
