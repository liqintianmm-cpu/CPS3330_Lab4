using System;
using System.Data.SqlClient;

class Program
{
    static void Main()
    {
        // Connect to SQL Server running in Docker
        string connStr =
            "Server=127.0.0.1,1433;Database=Users;User Id=sa;Password=ReallyStrongPwd123!;TrustServerCertificate=True;";

        using (SqlConnection conn = new SqlConnection(connStr))
        {
            conn.Open();
            Console.WriteLine("Connected!");

            SqlCommand cmd = new SqlCommand(
                "SELECT UserId, UserName, UserEmail FROM dbo.MyTable ORDER BY UserId;",
                conn
            );

            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    Console.WriteLine($"{reader["UserId"]}\t{reader["UserName"]}\t{reader["UserEmail"]}");
                }
            }
        }
    }
}