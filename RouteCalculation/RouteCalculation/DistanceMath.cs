namespace RouteCalculation
{
    public static class DistanceMath
    {
        public static double Distance(Coordinate coordinat_start, Coordinate coordinate_end)
        {
            double distance = Math.Sqrt((coordinat_start.X - coordinate_end.X) * (coordinat_start.X - coordinate_end.X) + (coordinat_start.Y - coordinate_end.Y) * (coordinat_start.Y - coordinate_end.Y));
            return distance;
        }
    }
}
