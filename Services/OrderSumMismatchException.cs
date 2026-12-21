namespace Services
{
    public class OrderSumMismatchException : Exception
    {
        public OrderSumMismatchException()
            : base("your SumOrder doesn't metch to the data, try to do the order again")
        {
        }
    }
}
