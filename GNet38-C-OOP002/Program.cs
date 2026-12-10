namespace GNet38_C_OOP002
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            // a) What is the difference between a class and a struct?
            // class is a reference type allaows inheritance and stores in heap
            // struct is a value type does not allow inheritance and stores in stack
            // b) Why are classes more suitable than structs for large applications?
            // because classes allows inheritance and polymorphism which makes it easier to manage large applications 
            #endregion

            #region Q2
            // a) Which class is the parent class?
            // Shipment is the parent class
            // b) Which class is the child class?
            // ExpressShipment is the child class
            // c) What members are inherited by ExpressShipment?
            // The TrackingCode
            // d) Why is inheritance better than duplicating the same code in multiple classes?
            // Inheritance allows code reusability and reduces redundancy, making the code easier.
            #endregion

            #region Part2
            #region Delivery Center

            Console.Write("Enter Delivery Center Name: ");
            string centerName = Console.ReadLine();

            DeliveryCenter center = new DeliveryCenter(centerName);

            #endregion
            #endregion
        }
    }
}
