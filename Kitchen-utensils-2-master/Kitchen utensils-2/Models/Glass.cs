using System;
using System.Collections.Generic;
using System.Text;

namespace Kitchen_utensils_2.Models
{
    public class Glass : Dishes
    {
        public string GlassType { get; set; }
        public double Water { get; set; }
        public bool IsFull { get; set; }
        public string Result { get; set; } = default!;
        public bool Dirty { get; set; }

        public Glass(string glasstype, string water, double volume, double size)
            : base(volume, size)
        {
            GlassType = glasstype;
            Water = 0;
            IsFull = false;
        }
        public string RazmerGlassType()
        {
            return $"{Size} размер";
        }
        public string ObymGlassType()
        {
            return $"{Volume} объем";
        }
        public void FullWater(string glasstype)
        {
            GlassType = IsFull ? glasstype : GlassType;
            Water = Volume;
            IsFull = true;
            Result = $"Стакан наполнен водой: {Water} мл";
        }
        public void Wash()
        {
            if(IsFull == false)
            {
                IsFull = true;
                Water = 0;
            }
            Dirty = false ;
            Result = $" {GlassType} стакан чист  ";
        }
    }
}
