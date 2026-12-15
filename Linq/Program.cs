using Linq.Data;
using Microsoft.EntityFrameworkCore;

namespace Linq;

public class Program
{
    public static void Main(string[] args)
    {
       ApplicationDBContext context = new ApplicationDBContext();

        //1-List all customers' first and last names along with their email addresses. 
        //var result = context.Customers
        //         .Select(c => new { c.FirstName, c.LastName, c.Email }).ToList();

        //foreach (var customer in result)
        //{
        //    Console.WriteLine($"Name: {customer.FirstName} {customer.LastName}, Email: {customer.Email}");
        //}

        //=======================================================================================
        //2- Retrieve all orders processed by a specific staff member (e.g., staff_id = 3).

        //var ordersByStaff = context.Orders
        //    .Where(o => o.StaffId == 3)
        //    .ToList();

        //foreach (var order in ordersByStaff)
        //{
        //    Console.WriteLine($"Order ID: {order.OrderId}, Customer ID: {order.CustomerId}, Order Date: {order.OrderDate}");
        //}
        //=======================================================================================
        //3- Get all products that belong to a category named "Mountain Bikes". 

        //var result = context.Products
        //          .Where(p => p.Category.CategoryName == "Mountain Bikes").ToList();
        //foreach (var product in result)
        //{
        //    Console.WriteLine($"Product Name: {product.ProductName}");
        //}
        //=======================================================================================

        //4-Count the total number of orders per store. 

        //var result = context.Orders
        //        .GroupBy(o => o.StoreId)
        //        .Select(g => new { StoreId = g.Key, OrderCount = g.Count() });
        //foreach (var store in result)
        //{
        //    Console.WriteLine($"Store ID: {store.StoreId}, Total Orders: {store.OrderCount}");
        //}
        //=======================================================================================
        //5- List all orders that have not been shipped yet (shipped_date is null). 

        //var result = context.Orders
        //        .Where(o => o.ShippedDate == null).ToList();
        //foreach (var order in result)
        //{
        //    Console.WriteLine($"Order ID: {order.OrderId}, Customer ID: {order.CustomerId}, Order Date: {order.OrderDate}");
        //}
        //=======================================================================================
        //6- Display each customer’s full name and the number of orders they have placed. 

        //var result = context.Customers
        //      .Select(c => new { FullName = c.FirstName + " " + c.LastName, OrderCount = c.Orders.Count() }).ToList();

        //foreach (var customer in result)
        //{
        //    Console.WriteLine($"Customer: {customer.FullName}, Total Orders: {customer.OrderCount}");
        //}
        //=======================================================================================
        //7- List all products that have never been ordered (not found in order_items). 

        //var result = context.Products
        //         .Where(p => !p.OrderItems.Any()).ToList();

        //foreach (var product in result)
        //{
        //    Console.WriteLine($"Product Name: {product.ProductName}");
        //}
        //=======================================================================================
        //8- Display products that have a quantity of less than 5 in any store stock. 

        //var result = context.Products
        //      .Where(p => p.Stocks.Any(s => s.Quantity < 5));

        //foreach (var product in result)
        //{
        //    Console.WriteLine($"Product Name: {product.ProductName}");
        //}
        //=======================================================================================
        //9- Retrieve the first product from the products table. 

        //var result = context.Products.FirstOrDefault();
        //if (result != null)
        //{
        //    Console.WriteLine($"Product Name: {result.ProductName}");
        //}
        //=======================================================================================
        //10- Retrieve all products from the products table with a certain model year. 

        //var result = context.Products
        //           .Where(p => p.ModelYear == 2023).ToList();

        //foreach (var product in result)
        //{
        //    Console.WriteLine($"Product Name: {product.ProductName}, Model Year: {product.ModelYear}");
        //}
        //=======================================================================================
        //11- Display each product with the number of times it was ordered. 

        //var result = context.Products
        //        .Select(p => new { ProductName = p.ProductName, OrderCount = p.OrderItems.Count() }).ToList();

        //foreach (var product in result)
        //{
        //    Console.WriteLine($"Product Name: {product.ProductName}, Total Orders: {product.OrderCount}");
        //}
        //=======================================================================================
        //12- Count the number of products in a specific category. 

        //int count = context.Products
        //           .Count(p => p.Category.CategoryName == "Mountain Bikes");

        //Console.WriteLine($"Number of Mountain Bikes: {count}");
        //=======================================================================================
        //13- Calculate the average list price of products. 
        //decimal? avgPrice = context.Products
        //               .Average(p => p.ListPrice);

        //Console.WriteLine($"Average List Price: {avgPrice}");
        //=======================================================================================
        //14- Retrieve a specific product from the products table by ID.

        //var product = context.Products
        //        .FirstOrDefault(p => p.ProductId == 1);

        //if (product != null)
        //{
        //    Console.WriteLine($"Product Name: {product.ProductName}, Model Year: {product.ModelYear}");
        //}
        //=======================================================================================
        //15- List all products that were ordered with a quantity greater than 3 in any order. 

        //var result = context.Products
        //           .Where(p => p.OrderItems.Any(oi => oi.Quantity > 3)).ToList();

        //foreach (var product in result)
        //{
        //    Console.WriteLine($"Product Name: {product.ProductName}");
        //}
        //=======================================================================================
        //16- Display each staff member’s name and how many orders they processed. 

        //var result = context.Staffs
        //        .Select(s => new { FullName = s.FirstName + " " + s.LastName, OrderCount = s.Orders.Count() }).ToList();

        //foreach (var staff in result)
        //{
        //    Console.WriteLine($"Staff: {staff.FullName}, Total Orders Processed: {staff.OrderCount}");
        //}
        //=======================================================================================
        //17- List active staff members only (active = true) along with their phone numbers. 

        //var result = context.Staffs
        //        .Where(s => s.Active == true)
        //        .Select(s => new { FullName = s.FirstName + " " + s.LastName, Phone = s.Phone }).ToList();

        //foreach (var staff in result)
        //{
        //    Console.WriteLine($"Staff: {staff.FullName}, Phone: {staff.Phone}");
        //}
        //=======================================================================================
        //18- List all products with their brand name and category name.

        //var result = context.Products
        //        .Select(p => new { ProductName = p.ProductName, BrandName = p.Brand.BrandName, CategoryName = p.Category.CategoryName }).ToList();

        //foreach (var product in result)
        //{
        //    Console.WriteLine($"Product: {product.ProductName}, Brand: {product.BrandName}, Category: {product.CategoryName}");
        //}
        //=======================================================================================
        //19- Retrieve orders that are completed. 

        //var result = context.Orders
        //        .Where(o => o.OrderStatus == 4);

        //foreach (var order in result)
        //{
        //    Console.WriteLine($"Order ID: {order.OrderId}, Customer ID: {order.CustomerId}, Order Date: {order.OrderDate}");
        //}
        //=======================================================================================
        //20- List each product with the total quantity sold (sum of quantity from order_items). 

        //var result = context.Products
        //        .Select(p => new { ProductName = p.ProductName, TotalQuantitySold = p.OrderItems.Sum(oi => oi.Quantity) }).ToList();

        //foreach (var product in result)
        //{
        //    Console.WriteLine($"Product: {product.ProductName}, Total Quantity Sold: {product.TotalQuantitySold}");
        //}

    }

}