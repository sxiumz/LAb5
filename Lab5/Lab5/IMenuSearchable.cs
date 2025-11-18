using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5
{
    public interface IMenuSearchable
    {
        bool Matches(string query);
    }

    public interface IPricable
    {
        decimal GetPrice();
    }
}