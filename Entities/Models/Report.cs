using System;
using System.Collections.Generic;
using System.Text;

namespace Lab11.Entities.Models
{
    public  class Report
    {
        public int Id { get; set; }
        public int CommentId { get; set; }
        public string? reason { get; set; }
        public DateTime RepoertedAt { get; set; }
    }
}
