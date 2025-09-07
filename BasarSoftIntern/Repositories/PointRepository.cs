using BasarSoftIntern.Entity;
using Npgsql;

namespace BasarSoftIntern.Repositories
{
    public class PointRepository : IPointRepository
    {
        private readonly NpgsqlDataSource _dataSource;

        public PointRepository(NpgsqlDataSource dataSource)
        {
            _dataSource = dataSource;
        }

        public Point Add(Point newPoint)
        {
            using (var connection = _dataSource.OpenConnection())
            {
                var command = new NpgsqlCommand(
                    "INSERT INTO points (name, wkt) VALUES (@Name, ST_GeomFromText(@WKT, 4326)) RETURNING id",
                    connection);

                command.Parameters.AddWithValue("Name", newPoint.Name);
                command.Parameters.AddWithValue("WKT", newPoint.WKT);

                var newId = (int)command.ExecuteScalar();
                newPoint.Id = newId;
            }
            return newPoint;
        }

        public bool Delete(int id)
        {
            using (var connection = _dataSource.OpenConnection())
            {
                var command = new NpgsqlCommand("DELETE FROM points WHERE id = @Id", connection);
                command.Parameters.AddWithValue("Id", id);
                return command.ExecuteNonQuery() > 0;
            }
        }

        public List<Point> GetAll()
        {
            var points = new List<Point>();
            using (var connection = _dataSource.OpenConnection())
            {
                var command = new NpgsqlCommand("SELECT id, name, ST_AsText(wkt) as wkt FROM points", connection);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        points.Add(MapPoint(reader));
                    }
                }
            }
            return points;
        }

        public Point GetById(int id)
        {
            Point point = null;
            using (var connection = _dataSource.OpenConnection())
            {
                var command = new NpgsqlCommand("SELECT id, name, ST_AsText(wkt) as wkt FROM points WHERE id = @Id", connection);
                command.Parameters.AddWithValue("Id", id);
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        point = MapPoint(reader);
                    }
                }
            }
            return point;
        }

        public Point GetByName(string name) => GetByStringField("name", name);

        public Point GetByWkt(string wkt) => GetByStringField("wkt", wkt);

        public Point Update(Point updatedPoint)
        {
            using (var connection = _dataSource.OpenConnection())
            {
                var command = new NpgsqlCommand(
                    "UPDATE points SET name = @Name, wkt = ST_GeomFromText(@WKT, 4326) WHERE id = @Id",
                    connection);

                command.Parameters.AddWithValue("Name", updatedPoint.Name);
                command.Parameters.AddWithValue("WKT", updatedPoint.WKT);
                command.Parameters.AddWithValue("Id", updatedPoint.Id);

                command.ExecuteNonQuery();
            }
            return updatedPoint;
        }

        private Point MapPoint(NpgsqlDataReader reader)
        {
            return new Point
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                Name = reader.GetString(reader.GetOrdinal("name")),
                WKT = reader.GetString(reader.GetOrdinal("wkt"))
            };
        }

        private Point GetByStringField(string fieldName, string value)
        {
            Point point = null;
            using (var connection = _dataSource.OpenConnection())
            {
                string whereClause = fieldName.Equals("wkt", StringComparison.OrdinalIgnoreCase)
                    ? "wkt = ST_GeomFromText(@Value, 4326)"
                    : $"\"{fieldName}\" = @Value";

                var commandText = $"SELECT id, name, ST_AsText(wkt) as wkt FROM points WHERE {whereClause}";
                var command = new NpgsqlCommand(commandText, connection);
                command.Parameters.AddWithValue("Value", value);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        point = MapPoint(reader);
                    }
                }
            }
            return point;
        }
    }
}