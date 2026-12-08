
using System.Collections.Generic;

namespace tagUMpay
{
    public static class PositionManager
    {
        private static List<Position> positions = new List<Position>
        {
            new Position(1, "Office Assistant", 550.00m, 85.94m),
            new Position(2, "Administrative Assistant", 600.00m, 93.75m),
            new Position(3, "HR Assistant", 650.00m, 101.56m),
            new Position(4, "Accounting Clerk", 650.00m, 101.56m),
            new Position(5, "Sales Associate", 600.00m, 93.75m),
            new Position(6, "IT Support Specialist", 750.00m, 117.19m),
            new Position(7, "Office Supervisor", 850.00m, 132.81m)
        };

        // Returns all available positions.
        public static List<Position> GetAllPositions()
        {
            return new List<Position>(positions);
        }

        // Finds a position using its Position ID.
        public static Position GetPositionById(int positionId)
        {
            return positions.Find(
                position => position.PositionId == positionId
            );
        }
    }
}
