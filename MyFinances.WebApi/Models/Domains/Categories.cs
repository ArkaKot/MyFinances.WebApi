using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace MyFinances.WebApi.Models.Domains
{
    public partial class Categories
    {
        public Categories()
        {
            Operations = new HashSet<Operations>();
        }

        public int Id { get; set; }
        public string Name { get; set; }

        public virtual ICollection<Operations> Operations { get; set; }
    }
}
