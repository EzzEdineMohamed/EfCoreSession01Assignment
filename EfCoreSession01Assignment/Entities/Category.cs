using System;
using System.Collections.Generic;
using System.Text;

namespace EfCoreSession01Assignment.Entities
{
    public class Category
    {
        public int id { get; set; }
        public string Name { get; set; }
        public string Desc { get; set; }
        public bool IsActive { get; set; }

        public ICollection<Book> Book { get; set; } = new List<Book>();
    }
}
