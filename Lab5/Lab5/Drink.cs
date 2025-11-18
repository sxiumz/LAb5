using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5
{
    public class Drink : MenuItem
    {
        public int VolumeMl { get; set; }
        public bool IsAlcoholic { get; set; }

        public Drink(int id, string name, decimal price, string category, int volumeMl, bool isAlcoholic)
            : base(id, name, price, category)
        {
            VolumeMl = volumeMl;
            IsAlcoholic = isAlcoholic;
        }

        public override decimal GetPrice() => Price;

        public override string ToString()
        {
            var alc = IsAlcoholic ? "алкогольний" : "безалкогольний";
            return $"{Name} ({VolumeMl} мл, {alc}, {Category}) - {Price} грн";
        }
    }

}
