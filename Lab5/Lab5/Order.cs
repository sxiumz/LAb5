using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5
{
    public class Order
    {
        private static int nextId = 100;
        private readonly List<MenuItem> items = new List<MenuItem>();

        public int Id { get; }
        public int TableNumber { get; private set; } // номер столика
        public IReadOnlyList<MenuItem> Items => items.AsReadOnly(); // інкапсуляція доступу
        public OrderStatus Status { get; private set; }
        public DateTime CreatedAt { get; }

        public Order(int tableNumber)
        {
            Id = System.Threading.Interlocked.Increment(ref nextId);
            TableNumber = tableNumber;
            Status = OrderStatus.New;
            CreatedAt = DateTime.Now;
        }

        // Додавання/видалення позицій
        public void AddItem(MenuItem item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            items.Add(item);
        }

        public bool RemoveItem(int menuItemId)
        {
            var item = items.FirstOrDefault(i => i.Id == menuItemId);
            if (item == null) return false;
            items.Remove(item);
            return true;
        }

        public decimal GetTotal()
        {
            return items.Sum(i => i.GetPrice());
        }

        public void ChangeStatus(OrderStatus newStatus)
        {
            // просте правило переходу (можна розширити)
            Status = newStatus;
        }

        public override string ToString()
        {
            return $"ID: {Id} | Стіл: {TableNumber} | Статус: {Status} | Сума: {GetTotal()} грн | Позицій: {items.Count}";
        }
    }

}
