using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace tagUMpay
{
    public static class PositionManager
    {
        // Returns all available positions from MySQL.
        public static List<Position> GetAllPositions()
        {
            List<Position> positions = new List<Position>();

            const string query = @"
                SELECT positionId, positionName, dailyRate, overtimeRate
                FROM positionstb
                ORDER BY positionId ASC;";

            using (MySqlConnection conn = DatabaseHelper.GetConnection())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            using (MySqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    positions.Add(new Position(
                        reader.GetInt32("positionId"),
                        reader.GetString("positionName"),
                        reader.GetDecimal("dailyRate"),
                        reader.GetDecimal("overtimeRate")
                    ));
                }
            }

            return positions;
        }

        // Finds a position using its Position ID from MySQL.
        public static Position GetPositionById(int positionId)
        {
            const string query = @"
                SELECT positionId, positionName, dailyRate, overtimeRate
                FROM positionstb
                WHERE positionId = @positionId
                LIMIT 1;";

            using (MySqlConnection conn = DatabaseHelper.GetConnection())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@positionId", positionId);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Position(
                            reader.GetInt32("positionId"),
                            reader.GetString("positionName"),
                            reader.GetDecimal("dailyRate"),
                            reader.GetDecimal("overtimeRate")
                        );
                    }
                }
            }

            return null;
        }
    }
}