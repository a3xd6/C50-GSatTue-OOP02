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
        }
    }
}
