using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Core__1.Models
{
    internal class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string ISBN_number { get; set; }
        public decimal Price { get; set; }
        public int Number_Of_Pages { get; set; }
        public DateTime Year_Published { get; set; }
        public bool InStock { get; set; }
    }
}
