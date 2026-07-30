using System;

class Customer
{
    private string _name;
    private Address _address;

    public Customer(string name, Address address)
    {
        _name = name;
        _address = address;
    }

    // Accessor for the customer's name
    public string GetName()
    {
        return _name;
    }

    // Accessor for the full formatted address string
    public string GetShippingAddressString()
    {
        return _address.GetFullAddress();
    }

    // Encapsulation principle: Delegates the country check down to the Address class
    public bool LivesInUSA()
    {
        return _address.IsInUSA();
    }
}
