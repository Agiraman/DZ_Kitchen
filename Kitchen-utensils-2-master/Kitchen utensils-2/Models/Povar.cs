using System;
using System.Collections.Generic;
using System.Text;

namespace Kitchen_utensils_2.Models
{
    public class Povar : IKuhonDeistviy, InterfaceKnife
    {
        
        public string Name { get; set; }
        public int Age { get; set; }
        public Cutlery Cutlery { get; set; }
        public Povar(string name,int age)
        {
           Name = name;
           Age = age;
           Cutlery = new Cutlery("", "", "");
        }
        public string СookIsUsingKnife(){ return $"Повар {Name} возраст {Age} года использует нож {Cutlery?.Knife}";}
        public string СookIsUsingSpoon(){  return $"{Name} использует ложку {Cutlery?.Spoon}";}
        public string СookIsUsingFork(){return $"{Name} использует вилку {Cutlery?.Fork}";}
        public string PovarRezatBread(string Bread){return $"{Name} режет {Bread}";}
        public string PovarMixed(string Soup){return $"{Name} мешает {Soup} готовы";}       
        public string PovarGonovit(string Salat){return $"{Name} готовит {Salat}";}
        public string FullWater(string glasstype){return $"Повар {Name} наполнил {glasstype} водой"; }
        
            
           
       
    } 
}
