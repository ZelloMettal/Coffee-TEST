using RouteCalculation;

namespace Coffee_console
{
    public class ConsoleGetOutData : IGetData, IOutData
    {
        public Coordinate GetData()
        {
            string raw_x;
            string raw_y;
            Console.WriteLine("Введите координаты точки Х: ");
            raw_x = Console.ReadLine();
            Console.WriteLine("Введите координаты точки Y: ");
            raw_y = Console.ReadLine();

            if (Double.TryParse(raw_x, out double new_x) && Double.TryParse(raw_y, out double new_y))
            {
                return new Coordinate(new_x, new_y);
            }
            else
            { 
                Console.WriteLine("Введены не корректные данные!\n");
                throw new ArgumentException();
            }
        }
        public void OutData(string text)
        {
            Console.WriteLine(text);
        }
    }
}
