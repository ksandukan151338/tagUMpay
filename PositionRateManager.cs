
using System.Collections.Generic;

namespace tagUMpay
{
    public class PositionRate
    {
        public int PositionId { get; set; }
        public decimal DailyRate { get; set; }
        public decimal OvertimeRate { get; set; }
    }

    public class PositionRateManager
    {
        private static List<PositionRate> rates =
            new List<PositionRate>();

        // ADD OR UPDATE POSITION RATE
        public static bool SaveRate(
            int positionId,
            decimal dailyRate,
            decimal overtimeRate)
        {
            if (positionId <= 0 ||
                dailyRate < 0 ||
                overtimeRate < 0)
            {
                return false;
            }

            PositionRate existingRate = GetRate(positionId);

            if (existingRate != null)
            {
                existingRate.DailyRate = dailyRate;
                existingRate.OvertimeRate = overtimeRate;
            }
            else
            {
                rates.Add(new PositionRate
                {
                    PositionId = positionId,
                    DailyRate = dailyRate,
                    OvertimeRate = overtimeRate
                });
            }

            return true;
        }

        // GET RATE BY POSITION ID
        public static PositionRate GetRate(int positionId)
        {
            foreach (PositionRate rate in rates)
            {
                if (rate.PositionId == positionId)
                {
                    return rate;
                }
            }

            return null;
        }

        // GET ALL POSITION RATES
        public static List<PositionRate> GetAllRates()
        {
            return new List<PositionRate>(rates);
        }

        // DELETE POSITION RATE
        public static bool DeleteRate(int positionId)
        {
            PositionRate rate = GetRate(positionId);

            if (rate != null)
            {
                rates.Remove(rate);
                return true;
            }

            return false;
        }
    }
}
