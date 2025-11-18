using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5
{
    public class Restaurant
    {
        private readonly List<MenuItem> menu = new List<MenuItem>();
        private readonly List<Order> orders = new List<Order>();

        // Додавання позицій у меню
        public void AddMenuItem(MenuItem item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            if (menu.Any(m => m.Id == item.Id)) throw new InvalidOperationException("Item з таким Id вже існує");
            menu.Add(item);
        }

        public IEnumerable<MenuItem> GetMenu() => menu.AsReadOnly();

        // Пошук у меню
        public IEnumerable<MenuItem> SearchMenu(string query)
        {
            return menu.Where(m => m.Matches(query));
        }

        // Робота із замовленнями
        public Order CreateOrder(int tableNumber)
        {
            var order = new Order(tableNumber);
            orders.Add(order);
            return order;
        }

        public bool DeleteOrder(int orderId) => orders.RemoveAll(o => o.Id == orderId) > 0;

        public Order FindOrderById(int id) => orders.FirstOrDefault(o => o.Id == id);

        public IEnumerable<Order> GetActiveOrders() => orders.AsReadOnly();

        // Додавання позицій у замовлення за ID позиції меню
        public bool AddMenuItemToOrder(int orderId, int menuItemId)
        {
            var order = FindOrderById(orderId);
            if (order == null) return false;
            var item = menu.FirstOrDefault(m => m.Id == menuItemId);
            if (item == null) return false;

            // Агрегація: додаємо посилання на існуючу MenuItem (можна копіювати, якщо потрібно)
            order.AddItem(item);
            return true;
        }

        public bool RemoveMenuItemFromOrder(int orderId, int menuItemId)
        {
            var order = FindOrderById(orderId);
            if (order == null) return false;
            return order.RemoveItem(menuItemId);
        }
    }
}
