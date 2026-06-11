using System;
using System.Collections.Generic;
using System.Text;

namespace Kitchen_utensils_2.Models
{
    public class Cutlery
    {
        public string Knife { get; set; }
        public string Spoon { get; set; }
        public string Fork { get; set; }
        public Cutlery(string knife, string spoon, string fork)
        {
            Knife = knife;
            Spoon = spoon;
            Fork = fork;
        }




    }
}
