using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5
{
    public class Dish : MenuItem
    {
        public string Portion { get; set; }
        public Dish(int id, string name, decimal price, string category, string portion)
            : base(id, name, price, category)
        {
            Portion = portion;
        }

        public override decimal GetPrice() => Price;

        public override string ToString()
        {
            return $"{Name} ({Portion}, {Category}) - {Price} грн";
        }
    }
}
