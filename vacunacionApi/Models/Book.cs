using System;
using System.Collections.Generic;

#nullable disable

namespace vacunacionApi.Models
{
    public partial class Book
    {
        public int IdBook { get; set; }
        public int? IdAuthor { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Section { get; set; }
        public string Genre { get; set; }
        public int? Year { get; set; }
        public string Publisher { get; set; }

        public virtual Author IdAuthorNavigation { get; set; }
    }
}
