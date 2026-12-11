using LinqApp.Data;
using LinqApp.Models;

namespace LinqApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ApplicationDbContext _context = new ApplicationDbContext();

            #region 1-List all customers' first and last names along with their email addresses
            var an1 = _context.Customers.Select(c => new
            {
                c.FirstName,
                c.LastName,
                c.Email
            });

            //foreach (var customer in an1)
            //{
            //    Console.WriteLine($"{customer.FirstName} {customer.LastName} , {customer.Email}");
            //}
            #endregion
            #region 2. Retrieve all orders processed by a specific staff member (e.g., staff_id = 3)
            var an2 = _context.Orders.Where(o => o.StaffId == 3);

            //foreach (var order in an2)
            //{
            //    Console.WriteLine($"{order.StaffId}, {order.OrderId} , {order.OrderDate}");
            //}
            #endregion
            #region 3.Get all products that belong to a category named "Mountain Bikes"
            var an3 = _context.Products.Where(p=> p.Category.CategoryName == "Mountain Bikes");

            //foreach (var product in an3)
            //{
            //    Console.WriteLine($"{product.ProductId} , {product.ProductName} , {product.ListPrice}");
            //}
            #endregion
            #region 4.Count the total number of orders per store
            var an4 = _context.Orders.GroupBy(o => o.Store.StoreName).Select(g => new
            {
                StoreName = g.Key,
                OrdersCount = g.Count()
            });

            //foreach (var item in an4)
            //{
            //    Console.WriteLine($"{item.StoreName} , {item.OrdersCount}");
            //}
            #endregion
            #region 5. List all orders that have not been shipped yet (shipped_date is null)
            var an5 = _context.Orders.Where(o => o.ShippedDate == null);
            //foreach (var order in an5)
            //{
            //    Console.WriteLine($"{order.OrderId} , {order.OrderDate} , {order.ShippedDate}");
            //}
            #endregion
            #region 6. Display each customer's full name and the number of orders they have placed
            var an6 = _context.Customers.Select(c => new
            {
                FullName = c.FirstName + " " + c.LastName,
                OrdersCount = c.Orders.Count()
            });

            //foreach (var item in an6)
            //{
            //    Console.WriteLine($"{item.FullName} , {item.OrdersCount}");
            //}
            #endregion
            #region 7. List all products that have never been ordered (not found in order_items)
            var an7 = _context.Products.Where(p => p.OrderItems.Count() == 0);

            //foreach (var product in an7)
            //{
            //    Console.WriteLine($"{product.ProductId} , {product.ProductName}");
            //}
            #endregion
            #region 8. Display products that have a quantity of less than 5 in any store stock
            var an8 = _context.Stocks.Where(s => s.Quantity < 5).Select(s => new
            {
                s.Product.ProductId,
                s.Product.ProductName,
                s.Quantity,
                s.StoreId
            });

            //foreach (var item in an8)
            //{
            //    Console.WriteLine($"{item.ProductId} , {item.ProductName} , Qty: {item.Quantity} , Store: {item.StoreId}");
            //}
            #endregion
            #region 9. Retrieve the first product from the products table
            var an9 = _context.Products.FirstOrDefault();

            //if (an9 != null)
            //    Console.WriteLine($"{an9.ProductId} , {an9.ProductName} , {an9.ListPrice}");
            #endregion
            #region 10. Retrieve all products from the products table with a certain model year
            var an10 = _context.Products.Where(p => p.ModelYear == 2019);

            //foreach (var product in an10)
            //{
            //    Console.WriteLine($"{product.ProductId} , {product.ProductName} , {product.ModelYear}");
            //}
            #endregion
            #region 11. Display each product with the number of times it was ordered
            var an11 = _context.Products.Select(p => new
                                                            {
                                                                p.ProductName,
                                                                TimesOrdered = p.OrderItems.Count()
                                                            });

            //foreach (var item in an11)
            //{
            //    Console.WriteLine($"{item.ProductName} , {item.TimesOrdered}");
            //}
            #endregion
            #region 12. Count the number of products in a specific category
            var an12 = _context.Products.Where(p => p.CategoryId == 7).Count();

            //Console.WriteLine($"Count: {an12}");
            #endregion
            #region 13. Calculate the average list price of products
            var an13 = _context.Products.Average(p => p.ListPrice);

            //Console.WriteLine($"Average Price: {an13}");
            #endregion
            #region 14. Retrieve a specific product from the products table by ID
            var an14 = _context.Products.Find(7);

            //if (an14 != null)
            //    Console.WriteLine($"{an14.ProductId} , {an14.ProductName} , {an14.ListPrice}");
            #endregion
            #region 15. List all products that were ordered with a quantity greater than 3 in any order
            var an15 = _context.Products.Where(p => p.OrderItems.Any(oi => oi.Quantity > 3));
            
            // لا توجد منتجات تم طلبها بكمية أكبر من 3 قطع في سطر طلب واحد داخل قاعدة البيانات

            //foreach (var product in an15)
            //{
            //    Console.WriteLine($"{product.ProductId} , {product.ProductName}");
            //}
            #endregion
            #region 16. Display each staff member's name and how many orders they processed
            var an16 = _context.Staffs.Select(s => new
                                                        {
                                                            StaffName = s.FirstName + " " + s.LastName,
                                                            OrdersCount = s.Orders.Count()
                                                        });

            //foreach (var item in an16)
            //{
            //    Console.WriteLine($"{item.StaffName} , {item.OrdersCount}");
            //}
            #endregion
            #region 17. List active staff members only (active = true) along with their phone numbers
            var an17 = _context.Staffs.Where(s => s.Active == 1).Select(s => new 
                                                                    { 
                                                                        s.FirstName,
                                                                        s.LastName,
                                                                        s.Phone
                                                                    });

            //foreach (var staff in an17)
            //{
            //    Console.WriteLine($"{staff.FirstName} {staff.LastName} , {staff.Phone}");
            //}
            #endregion
            #region 18. List all products with their brand name and category name
            var an18 = _context.Products.Select(p => new
                                                                {
                                                                    p.ProductName,
                                                                    p.Brand.BrandName,
                                                                    p.Category.CategoryName
                                                                });

            //foreach (var item in an18)
            //{
            //    Console.WriteLine($"{item.ProductName} , {item.BrandName} , {item.CategoryName}");
            //}
            #endregion
            #region 19. Retrieve orders that are completed
            var an19 = _context.Orders.Where(o => o.OrderStatus == 4);
            // مافيش اي اوردر مكتمل في الداتا بيز 

            //foreach (var order in an19)
            //{
            //    Console.WriteLine($"{order.OrderId} , {order.OrderDate} , {order.OrderStatus}");
            //}
            #endregion
            #region 20. List each product with the total quantity sold (sum of quantity from order_items)
            var an20 = _context.Products.Select(p => new
                                                                {
                                                                    p.ProductName,
                                                                    TotalQuantity = p.OrderItems.Sum(ori => ori.Quantity)
                                                                });

            //foreach (var item in an20)
            //{
            //    Console.WriteLine($"{item.ProductName} , {item.TotalQuantity}");
            //}
            #endregion
        }
    }
}