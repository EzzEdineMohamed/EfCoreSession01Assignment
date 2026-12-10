using System;
using System.Collections.Generic;
using System.Text;

namespace EfCoreSession01Assignment.Entities
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } 
        public string ISBN { get; set; } 
        public int Price { get; set; }
        public int NumberOfPages { get; set; }
        public DateTime PublishYear { get; set; }
        public bool IsInStock { get; set; }
        public int AuthorId { get; set; }
        public Author Author { get; set; }
        public int CategoryId { get; set; }
        public Category category { get; set; }
    }
}
