using System;
using System.Collections.Generic;
using System.Text;

namespace Kitchen_utensils_2.Models
{
   public class Products
   {
        public string Bread { get; set; }   
        public string Soup { get; set; }  
        public string Salat { get; set; }
      
    
        public Products(string bread,string soup,string salat )
        {
           Bread = bread; 
           Soup = soup;        
           Salat = salat;
           
        }
   }
    
}

