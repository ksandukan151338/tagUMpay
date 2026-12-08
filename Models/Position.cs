
namespace tagUMpay
{
    public class Position
    {
        public int PositionId { get; set; }
        public string PositionName { get; set; }
        public decimal DailyRate { get; set; }
        public decimal OvertimeRate { get; set; }

        public Position(
            int positionId,
            string positionName,
            decimal dailyRate,
            decimal overtimeRate)
        {
            PositionId = positionId;
            PositionName = positionName;
            DailyRate = dailyRate;
            OvertimeRate = overtimeRate;
        }
    }
}

