using OopShop;

var order = new Order();
order.Add(new Product("Keyboard", 150));
order.Add(new Product("Mouse", 80));
Receipt.Print(order);
