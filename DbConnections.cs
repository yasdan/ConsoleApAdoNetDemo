using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient; // SQL Server client library
using System.Data;
using System.Runtime.InteropServices; // Base classes for ADO.NET data access like DataTable, DataSet, etc.

namespace ConsoleApAdoNetDemo
{
    internal class DbConnections
    {
        static string connectionString = @"Data Source=DESKTOP-ABDUL\SQLEXPRESS;Initial Catalog=AbdulDB;Integrated Security=True";            // Create a SqlConnection object
        public static void ShowDataFromCustomer()
        {
            // Define the connection string
            try {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    // Open the connection
                    connection.Open();
                    // Replace the following block in ShowConnectionString method:

                    SqlCommand command = new SqlCommand()
                    {
                        Connection = connection,
                        CommandText = "dbo.pr_ShowAllCustomers",
                        CommandType = CommandType.StoredProcedure
                    };
                

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        DataSet dataSet = new DataSet();
                        adapter.Fill(dataSet);
                        adapter.Update(dataSet);
                       // adapter.SelectCommand.CommandTimeout = 60; // Set command timeout to 60 seconds
                      // adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                       // adapter.SelectCommand.Parameters.Clear();

                       
                        // Display the data

                        foreach (DataRow row in dataSet.Tables[0].Rows) {

                            Console.WriteLine($"Customer ID: {row[0]} , Name: {row[1]},City:{row[2]}, Email: {row[3]} , Mobile: {row[4]}");
                            Console.WriteLine();
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }

        }

    }
}
