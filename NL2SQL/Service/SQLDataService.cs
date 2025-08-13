using Microsoft.Data.SqlClient;
using System.Text.Json;

namespace NL2SQL.Service
{
    public class SQLDataService
    {
        public static string ExecuteQueryAsJson(string connectionString, string sqlQuery)
        {
            var resultList = new List<Dictionary<string, object>>();

            using var connection = new SqlConnection(connectionString);
            using var command = new SqlCommand(sqlQuery, connection);

            connection.Open();
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                var row = new Dictionary<string, object>();
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                }
                resultList.Add(row);
            }

            return JsonSerializer.Serialize(resultList, new JsonSerializerOptions
            {
                WriteIndented = true
            });
        }
    }
}
