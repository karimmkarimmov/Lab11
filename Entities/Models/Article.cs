using System;
using System.Collections.Generic;
using System.Text;

namespace Lab11.Entities.Models
{
    public class Article
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Content { get; set; }
        public DateTime CreatedAt { get; set; }
        public int ViewCount { get; set; }

    }
}
