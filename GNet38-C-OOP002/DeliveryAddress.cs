using System;
using System.Collections.Generic;
using System.Text;

namespace GNet38_C_OOP002
{
    internal struct DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{City}, {Street}, Building {BuildingNumber}";
        }
    }
}
