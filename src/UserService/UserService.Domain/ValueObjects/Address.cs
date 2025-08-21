using System;

namespace UserService.Domain.ValueObjects;

public class Address
{
    public string Street { get; set; }
    public string Number { get; set; }
    public string City { get; set; }
    public string State { get; set; }
    public string Country { get; set; }
    public string PostalCode { get; set; }

    public Address() { }
    public Address(string street, string number, string city, string state, string country, string postalCode)
    {
        Street = street;
        Number = number;
        City = city;
        State = state;
        Country = country;
        PostalCode = postalCode;
    }

    public override bool Equals(object obj) =>
        obj is Address other &&
        Street == other.Street &&
        Number == other.Number && 
        City == other.City &&
        State == other.State &&
        Country == other.Country &&
        PostalCode == other.PostalCode;

    public override int GetHashCode() =>
        HashCode.Combine( Street,  Number,  City,  State,  Country,  PostalCode);
}
