using MySql.Data.MySqlClient;
using System;
using System.Data;

namespace Laba4WindowsForms
{
    public class DataBase : IDisposable
    {
        private MySqlConnection connection;

        public DataBase()
        {
            connection = new MySqlConnection("server=localhost;port=3306;username=root;password=root;database=atc");
        }

        public void OpenConnection()
        {
            if (connection.State == ConnectionState.Closed)
                connection.Open();
        }

        public void CloseConnection()
        {
            if (connection.State == ConnectionState.Open)
                connection.Close();
        }

        public MySqlConnection GetConnection()
        {
            return connection;
        }

       
        private bool disposed = false;

        protected virtual void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                {
                    connection?.Dispose();
                }
                disposed = true;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this); 
        }
    }
}