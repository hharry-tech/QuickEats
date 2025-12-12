using System;
using System.Collections.Generic;

namespace quickeats.Models
{
    public class BlogDetailViewModel
    {
        public Blog Blog { get; set; }
        public List<Blog> PopularBlogs { get; set; }
        public string Author { get; set; } = "Admin"; // default admin author
    }
}
