
using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace IOTModel
{
    class Db
    {
        private readonly string connectionString;

        public Db()
        {
            // Load credentials from environment variables.
            // Do not store real credentials in this source file.
            string server = Environment.GetEnvironmentVariable("IOTMODEL_DB_SERVER");
            string database = Environment.GetEnvironmentVariable("IOTMODEL_DB_NAME");
            string user = Environment.GetEnvironmentVariable("IOTMODEL_DB_USER");
            string password = Environment.GetEnvironmentVariable("IOTMODEL_DB_PASSWORD");

            if (string.IsNullOrWhiteSpace(server) ||
                string.IsNullOrWhiteSpace(database) ||
                string.IsNullOrWhiteSpace(user) ||
                string.IsNullOrWhiteSpace(password))
            {
                connectionString = null;
                return;
            }

            MySqlConnectionStringBuilder builder =
                new MySqlConnectionStringBuilder();

            builder.Server = server;
            builder.Database = database;
            builder.UserID = user;
            builder.Password = password;
            builder.Port = 3306;

            connectionString = builder.ConnectionString;
        }

        public bool NewTx(byte[] data, string rfid, ref int refid)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                return false;

            try
            {
                using (MySqlConnection con =
                    new MySqlConnection(connectionString))
                {
                    con.Open();

                    string sql =
                        "INSERT INTO transactions " +
                        "(captureddatetime, rfidtag, photo, status) " +
                        "VALUES (@datetime, @rfid, @photo, 'N')";

                    using (MySqlCommand cmd = new MySqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@datetime", DateTime.Now);
                        cmd.Parameters.AddWithValue("@rfid", rfid);
                        cmd.Parameters.AddWithValue("@photo", data);

                        cmd.ExecuteNonQuery();
                        refid = (int)cmd.LastInsertedId;
                    }
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        public DataTable isApproved(int reqid)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                return new DataTable();

            try
            {
                using (MySqlConnection con =
                    new MySqlConnection(connectionString))
                {
                    con.Open();

                    string sql =
                        "SELECT * FROM transactions WHERE id = @id";

                    using (MySqlCommand cmd = new MySqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@id", reqid);

                        using (MySqlDataAdapter adapter =
                            new MySqlDataAdapter(cmd))
                        {
                            DataTable table = new DataTable();
                            adapter.Fill(table);
                            return table;
                        }
                    }
                }
            }
            catch
            {
                return new DataTable();
            }
        }
    }
}
