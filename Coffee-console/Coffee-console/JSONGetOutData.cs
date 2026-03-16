using RouteCalculation;
using System.Text.Json;

namespace Coffee_console
{
    public class JSONGetOutData : IGetListData, IOutData
    {
        public Coordinate[] GetListData()
        {
            List<Coordinate> settings = new List<Coordinate>();
            try
            {             
                using (FileStream fs = new FileStream("responce.json", FileMode.Open))
                {
                    try
                    {
                        settings = JsonSerializer.Deserialize<List<Coordinate>>(fs);
                    }
                    catch (JsonException ex)
                    {
                        throw new JsonException(ex.Message);
                    }
                }
            }
            catch (FileNotFoundException ex) 
            {
                throw new JsonException(ex.Message);
            }
            return settings.ToArray();
        }

        public void OutData(string text)
        {
            Console.WriteLine(text);
        }
    }
}
