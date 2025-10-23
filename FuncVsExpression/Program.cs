using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;

record Product(int Id, string Name, string Category, decimal Price, bool IsActive);

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        var products = new List<Product>
        {
            new(1, "C# in Depth", "Books", 45.5m, true),
            new(2, "Keyboard", "Electronics", 25m, true),
            new(3, "ASP.NET Core Guide", "Books", 55m, true),
            new(4, "Mouse", "Electronics", 20m, false),
            new(5, "Data Science 101", "Books", 39.99m, true),
            new(6, "Laptop", "Electronics", 999.99m, true),
            new(7, "Notebook", "Books", 4.5m, false)
        };

        decimal min = 30m;
        decimal max = 60m;
        string category = "Books";

        Expression<Func<Product, bool>> onlyActive = p => p.IsActive;
        Expression<Func<Product, bool>> byCategory = p => p.Category == category;
        Expression<Func<Product, bool>> byPriceRange = p => p.Price >= min && p.Price <= max;

        var combined = onlyActive.AndAlso(byCategory).AndAlso(byPriceRange);
        
        var filter = combined.Compile();

        var query = products
            .Where(filter)
            .OrderBy(p => p.Price)
            .ThenBy(p => p.Name)
            .Select(p => new { p.Id, p.Name, p.Price });

        Console.WriteLine($"Активні товари '{category}' з ціною від {min} до {max}:\n");
        foreach (var item in query)
        {
            Console.WriteLine($"Id: {item.Id}, Name: {item.Name}, Price: {item.Price:C}");
        }

        Console.WriteLine("\nСтруктура виразу (лямбда = дані):");
        Console.WriteLine(combined);
    }
}

public static class ExpressionExtensions
{
    public static Expression<Func<T, bool>> AndAlso<T>(
        this Expression<Func<T, bool>> expr1,
        Expression<Func<T, bool>> expr2)
    {
        var parameter = expr1.Parameters[0];
        var visitor = new ReplaceParameterVisitor(expr2.Parameters[0], parameter);
        var body = Expression.AndAlso(expr1.Body, visitor.Visit(expr2.Body)!);
        return Expression.Lambda<Func<T, bool>>(body, parameter);
    }
    private class ReplaceParameterVisitor : ExpressionVisitor
    {
        private readonly ParameterExpression _oldParam;
        private readonly ParameterExpression _newParam;
        public ReplaceParameterVisitor(ParameterExpression oldParam, ParameterExpression newParam)
        {
            _oldParam = oldParam;
            _newParam = newParam;
        }
        protected override Expression VisitParameter(ParameterExpression node)
            => node == _oldParam ? _newParam : base.VisitParameter(node);
    }
}
