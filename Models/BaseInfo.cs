using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CClub.API.Models
{
    public class Menu
    {
        public string MenuName { get; set; }

        public int ParentId { get; set; }

        public bool IsShow { get; set; }

        public int ItemOrder { get; set; }

        public string Icon { get; set; }

    }

    public class Content
    {
        public string HTMLContent { get; set; }

        public string ImageURL { get; set; }

        public string InsDate { get; set; }

       

    }

    public class CustControl
    {
        public string phone { get; set; }

    }
}
