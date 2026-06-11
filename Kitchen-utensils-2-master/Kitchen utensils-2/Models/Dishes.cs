
using System;
namespace Kitchen_utensils_2.Models
{
    public class Dishes
    {
        public double Volume { get; set; }
        public double Size { get; set; }

        public Dishes(double volume, double size)
        {
            Volume = volume;
            Size = size;
        }
    }
}

