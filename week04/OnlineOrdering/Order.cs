using System;
using System.Collections.Generic;

class Order
{
    private List<Product> _products;
    private Customer _customer;

    public Order(Customer customer)
    {
        _customer = customer;
        _products = new List<Product>();
    }

    public void AddProduct(Product product)
    {
        _products.Add(product);
    }

    // Calculates base price plus structural domestic vs international shipping fee
    public double CalculateTotalCost()
    {
        double total = 0;

        foreach (Product product in _products)
        {
            total += product.GetTotalCost();
        }

        // Apply dynamic shipping costs based on encapsulation lookup
        double shippingCost = _customer.LivesInUSA() ? 5.00 : 35.00;
        total += shippingCost;

        return total;
    }

    // Returns formatted details for warehousing operations
    public string GetPackingLabel()
    {
        string label = "--- PACKING LABEL ---\n";
        foreach (Product product in _products)
        {
            label += $"Product: {product.GetName()} (ID: {product.GetProductId()})\n";
        }
        return label;
    }

    // Returns formatted details for logistics shipping couriers
    public string GetShippingLabel()
    {
        string label = "--- SHIPPING LABEL ---\n";
        label += $"{_customer.GetName()}\n{_customer.GetShippingAddressString()}\n";
        return label;
    }
}
