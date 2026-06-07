using Microsoft.Data.SqlClient;

namespace BankAPI.Helpers
{
    public class DatabaseHelper
    {
        public List<object> GetAllAccounts()
        {
            string connectionString =
                "Server=localhost\\SQLEXPRESS;Database=BankDB;Trusted_Connection=True;TrustServerCertificate=True";

            List<object> accounts = new();

            using SqlConnection con = new(connectionString);

            con.Open();

            string query = "SELECT * FROM Accounts";

            using SqlCommand cmd = new(query, con);

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                accounts.Add(new
                {
                    ID = reader["ID"],
                    AccountHolder = reader["AccountHolder"],
                    Balance = reader["Balance"]
                });
            }

            return accounts;
        }
    }
}