using Lab5;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        var restaurant = new Restaurant();

        // --- Заповнюємо меню ---
        var menuItems = new MenuItem[]
        {
            new Dish(1, "Борщ", 120m, "Перше", "Перше"),
            new Dish(2, "Біфштекс", 250m, "Головне", "Друге"),
            new Drink(3, "Кава", 60m, "Гарячі напої", 200, false),
            new Drink(4, "Червоне вино", 180m, "Напої", 150, true),
            new Drink(5, "Апельсиновий сік", 70m, "Напої", 250, false)
        };
        foreach (var mi in menuItems) restaurant.AddMenuItem(mi);

        // Вивід меню
        PrintHeader("МЕНЮ РЕСТОРАНУ");
        foreach (var m in restaurant.GetMenu())
        {
            Console.WriteLine($"{m.Id}. {m}");
        }
        PrintLine();

        // --- Створення замовлення ---
        var order = restaurant.CreateOrder(tableNumber: 5);
        Console.WriteLine($"Створено нове замовлення для столика №{order.TableNumber} (ID: {order.Id})");

        // Додаємо позиції за ID меню
        restaurant.AddMenuItemToOrder(order.Id, 1); // Борщ
        Console.WriteLine("Додано позицію: Борщ");
        restaurant.AddMenuItemToOrder(order.Id, 3); // Кава
        Console.WriteLine("Додано позицію: Кава");

        Console.WriteLine($"Поточна сума: {order.GetTotal()} грн");
        PrintLine();

        // --- Зміна статусів (enum) ---
        Console.WriteLine($"Статус замовлення: {order.Status}");
        order.ChangeStatus(OrderStatus.InProgress);
        Console.WriteLine($"> Змінено статус: {order.Status}");
        order.ChangeStatus(OrderStatus.Ready);
        Console.WriteLine($"> Змінено статус: {order.Status}");
        order.ChangeStatus(OrderStatus.Paid);
        Console.WriteLine($"> Змінено статус: {order.Status}");
        PrintLine();

        // --- Пошук в меню (приклад пошуку за назвою/категорією) ---
        Console.WriteLine("Пошук в меню за запитом 'вино':");
        var found = restaurant.SearchMenu("вино");
        foreach (var f in found) Console.WriteLine($"- {f}");
        PrintLine();

        // --- Демонстрація upcast / downcast ---
        Console.WriteLine("Демонстрація upcast/downcast:");
        // upcast: конкретний Drink в MenuItem
        MenuItem upcasted = new Drink(10, "Текіла", 200m, "Напої", 50, true); // автоматичний upcast до MenuItem
        Console.WriteLine($"Upcasted as MenuItem: {upcasted.Name} ({upcasted.GetType().Name})");

        // downcast: перевіряємо і витягуємо специфічну властивість Drink
        if (upcasted is Drink d)
        {
            Console.WriteLine($"Downcast success — об'єм: {d.VolumeMl} мл, алкогольний: {d.IsAlcoholic}");
        }
        else
        {
            Console.WriteLine("Downcast failed.");
        }
        PrintLine();

        // --- Перегляд усіх замовлень ---
        Console.WriteLine("--- УСІ ЗАМОВЛЕННЯ ---");
        foreach (var o in restaurant.GetActiveOrders())
        {
            Console.WriteLine(o);
            foreach (var it in o.Items)
            {
                Console.WriteLine($"   - {it}");
            }
        }
        PrintLine();

        // --- Демонстрація видалення позиції ---
        Console.WriteLine("Видаляємо з замовлення Каву (ID 3)...");
        var removed = restaurant.RemoveMenuItemFromOrder(order.Id, 3);
        Console.WriteLine(removed ? "Кава видалена" : "Кава не знайдена в замовленні");
        Console.WriteLine($"Нова сума: {order.GetTotal()} грн");
        PrintLine();

        // --- Додатковий приклад: створення нового замовлення і сортування/фільтрація ---
        var o2 = restaurant.CreateOrder(tableNumber: 2);
        restaurant.AddMenuItemToOrder(o2.Id, 2); // Біфштекс
        restaurant.AddMenuItemToOrder(o2.Id, 4); // Вино

        Console.WriteLine("Сортування замовлень за сумою (спадання):");
        var sorted = restaurant.GetActiveOrders().OrderByDescending(x => x.GetTotal());
        foreach (var so in sorted)
        {
            Console.WriteLine(so);
        }
        PrintLine();

        // --- Пошук замовлення за ID ---
        Console.WriteLine($"Пошук замовлення за ID: {o2.Id}");
        var foundOrder = restaurant.FindOrderById(o2.Id);
        if (foundOrder != null)
        {
            Console.WriteLine("Знайдено: " + foundOrder);
        }
        else
        {
            Console.WriteLine("Не знайдено замовлення");
        }

        PrintLine();
        Console.WriteLine("Кінець демонстрації. Натисніть Enter для виходу...");
        Console.ReadLine();
    }

    static void PrintHeader(string title)
    {
        Console.WriteLine($"--- {title} ---");
    }

    static void PrintLine()
    {
        Console.WriteLine(new string('-', 40));
    }
}