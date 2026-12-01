using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Core__1.Models
{
    internal class Authors
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string EmailAddress { get; set; }
        public string ShortBiography { get; set; }
        public DateTime DateOfBirth { get; set; }

    }
}
