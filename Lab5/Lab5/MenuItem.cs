using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Lab5
{
    public abstract class MenuItem : IMenuSearchable, IPricable
    {
     
        private int id;
        private string name;
        private decimal price;
        private string category;

        protected MenuItem(int id, string name, decimal price, string category)
        {
            this.id = id;
            this.name = name;
            this.price = price;
            this.category = category;
        }

        public int Id => id;
        public string Name
        {
            get => name;
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Name не може бути порожнім");
                name = value;
            }
        }
        public decimal Price
        {
            get => price;
            set
            {
                if (value < 0) throw new ArgumentException("Price не може бути від'ємним");
                price = value;
            }
        }
        public string Category
        {
            get => category;
            set => category = value ?? "";
        }

        public abstract decimal GetPrice();

        public virtual bool Matches(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return true;
            query = query.ToLowerInvariant();
            return Name.ToLowerInvariant().Contains(query) || Category.ToLowerInvariant().Contains(query);
        }

        public override string ToString()
        {
            return $"{Name} ({Category}) - {Price} грн";
        }

    }
}
