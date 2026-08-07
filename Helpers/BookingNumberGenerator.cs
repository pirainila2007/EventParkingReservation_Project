namespace EventParkingReservation.Helpers
{
    public static class BookingNumberGenerator
    {

        public static string Generate()
        {

            return "BK-"
                + DateTime.Now
                .ToString("yyyyMMddHHmmss");

        }

    }
}