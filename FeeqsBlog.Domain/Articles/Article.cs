using System;
using System.Collections.Generic;
using System.Text;
using FeeqsBlog.Domain.Abstractions;

namespace FeeqsBlog.Domain.Articles
{
    public class Article : Entity
    {
        public required string Title { get; set; }
        public string? Content { get; set; }
        public DateTime DatePublished { get; set; }
        public bool IsPublished { get; set; }

    }
}
