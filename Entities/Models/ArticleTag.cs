using System;
using System.Collections.Generic;
using System.Text;

namespace Lab11.Entities.Models
{
    public class ArticleTag
    {
        public Article? Article { get; set; }
        public int ArticleId { get; set; }
        public Tag? Tag { get; set; }
        public int TagId { get; set; }
    }
}
