using RouteCalculation;

namespace Coffee_console
{
    public class GetDistanceService
    {
        private readonly ConsoleGetOutData _getOutData;
        private readonly JSONGetOutData _jsonGetOutData;
        public GetDistanceService(ConsoleGetOutData getOutData, JSONGetOutData jsonGetOutData)
        {
            _getOutData = getOutData;
            _jsonGetOutData = jsonGetOutData;
        }

        public void StartConsoleDistance() 
        {
            Coordinate start = _getOutData.GetData();
            Coordinate end = _getOutData.GetData();
            double distance = DistanceMath.Distance(start, end);
            _getOutData.OutData(distance.ToString());
        }

        public void StartJSONDistance()
        { 
            Coordinate[] coordinates = _jsonGetOutData.GetListData();
            double distance = DistanceMath.Distance(coordinates[0], coordinates[1]);
            _jsonGetOutData.OutData(distance.ToString());
        }
    }
}
