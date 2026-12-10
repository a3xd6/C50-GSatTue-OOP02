using C50_GSatTue_OOP02.Classes;
using C50_GSatTue_OOP02.Structs;

namespace C50_GSatTue_OOP02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 : Theoretical Questions

            #region Question 1

            #region a]

            // first: struct
            // struct is value type, stored in stack, it cannot inherit, assignment copies the value,
            // default parameterless constructor always exist, and it use for simple, small data and short life-time at stack

            // Second: Class
            // class is reference type, stored reference in stack and the object in heap , it can inherites, assignment copies the reference,
            // default parameterless constructor will removed when you make any constructor, and it use for complex data and inheritance.

            #endregion

            #region b]

            // Classes are more suitable for large applications because they support inheritance
            // within classes so you can make relations between complex objects and data, and reuse code
            // so it is easier to organize and maintain large applications.

            #endregion

            #endregion

            #region Question 2

            //a] Shipment
            //b] ExpressShipment
            //c] TrackingCode
            //d] beacause you can modifiy the base class instead of modifiying each class separately
            //   so the code is easy to maintain.

            #endregion

            #endregion

            #region Practical Questions
            //1]-------------------------
            DeliveryCenter center = new DeliveryCenter();

            //2]--------------------------
            do
            {

            Console.WriteLine("Enter Delivery Name Center: ");
            center.CenterName = Console.ReadLine()!;
                
            }
            while (string.IsNullOrWhiteSpace(center.CenterName));
            
            // 3],4],5],6],7]-----------------
            for (int i = 0; i < 3; i++)
            {

                bool isParsed;

                if (i==0)
                {
                    Console.WriteLine("================================");
                    Console.WriteLine($"Enter Standard Shipment Data");                    
                    Console.WriteLine("================================");
                }
                else if(i==1)
                {
                    Console.WriteLine("================================");
                    Console.WriteLine($"Enter Express Shipment Data");
                    Console.WriteLine("================================");
                }
                else if(i==2)
                {
                    Console.WriteLine("================================");
                    Console.WriteLine($"Enter International Shipment Data");
                    Console.WriteLine("================================");
                }


                string trackCode;
                do
                {

                    Console.Write("Tracking Code: ");
                    trackCode = Console.ReadLine()!;
                }
                while (string.IsNullOrWhiteSpace(trackCode));


                string desc;
                do
                {

                    Console.Write("Description: ");
                    desc = Console.ReadLine()!;
                }
                while (string.IsNullOrWhiteSpace(desc));


                decimal wei;
                do
                {

                    Console.Write("Weight: ");
                    isParsed = decimal.TryParse(Console.ReadLine(), out wei);
                }
                while (!isParsed || wei < 0);


                decimal delFee;
                do
                {

                    Console.Write("Delivery Fee: ");
                    isParsed = decimal.TryParse(Console.ReadLine(), out delFee);
                }
                while (!isParsed || delFee < 0);



                decimal exFee=0;
                if (i == 1)
                {
                    do
                    {

                        Console.Write("Extra Fee: ");
                        isParsed = decimal.TryParse(Console.ReadLine(), out exFee);
                    }
                    while (!isParsed || exFee < 0);

                }


                decimal cusFee=0;
                string country="";
                if (i == 2)
                {
                    do
                    {

                        Console.Write("Customs Fee: ");
                        isParsed = decimal.TryParse(Console.ReadLine(), out cusFee);
                    }
                    while (!isParsed || cusFee < 0);

                    do
                    {

                        Console.Write("Destination Country: ");
                        country = Console.ReadLine()!;
                    }
                    while (string.IsNullOrWhiteSpace(country));

                }






                string city;
                do
                {

                    Console.Write("City: ");
                    city = Console.ReadLine()!;
                }
                while (string.IsNullOrWhiteSpace(city));



                string street;
                do
                {

                    Console.Write("Sreet: ");
                    street = Console.ReadLine()!;
                }
                while (string.IsNullOrWhiteSpace(street));



                int buildNum;
                do
                {
                    Console.Write("Building Number: ");
                    isParsed = int.TryParse(Console.ReadLine(), out buildNum);

                }
                while (!isParsed || buildNum < 0);


                if (i == 0)
                {
                    StandardShipment shipment = new StandardShipment(trackCode, desc, wei, delFee, new DeliveryAddress(city, street, buildNum));
                    center.AddShipment(shipment);
                }
                else if (i == 1)
                {
                    ExpressShipment shipment = new ExpressShipment(trackCode, desc, wei, delFee, exFee, new DeliveryAddress(city, street, buildNum));
                    center.AddShipment(shipment);
                }
                else if (i == 2)
                {
                    InternationalShipment shipment = new InternationalShipment(trackCode, desc, wei, delFee,cusFee,country, new DeliveryAddress(city, street, buildNum));
                    center.AddShipment(shipment);
                }

                Console.WriteLine("Shipment added successfully.");
            }

            // 8]------------------------

            Console.WriteLine("================================");
            Console.WriteLine($"Delivery Center: {center.CenterName}");
            Console.WriteLine("================================");
            center.PrintAllShipments();

            // 9]---------------------------
            Console.Write("Enter a tracking code to search: ");
            string trackCodeSearch = Console.ReadLine()!;


            if (string.Equals(center[trackCodeSearch]?.TrackingCode, trackCodeSearch, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Shipment found: ");
                center[trackCodeSearch].PrintShipment();
            }
            else
                Console.WriteLine("Shipment not found");

            // 10],11]-------------------------
            Console.WriteLine("Enter Tracking Code to Remove: ");
            string removeTrackCode = Console.ReadLine()!;


            if (center.RemoveShipment(removeTrackCode)) 
            {
                Console.WriteLine("Shipment removed successfully.");
                Console.WriteLine("================================");
                Console.WriteLine("===== Remaining Shipment =====");
                Console.WriteLine("================================");
                center.PrintAllShipments();
            }
            else
            {
                Console.WriteLine("Not Found");
            }
            

            #endregion
        }

    }
}
