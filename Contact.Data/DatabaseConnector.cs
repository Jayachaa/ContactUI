using System.Data;
using System.Data.SqlClient;

namespace Contact.Data
{
	public class DatabaseConnector
	{
		#region Fields
		private static readonly string connectionString = "Server=localhost;Database=TestDB;Trusted_Connection=True;";
		#endregion

		#region Publics
		public DataTable GetTable(string strQuery)
		{
			using SqlConnection sqlConnection = new SqlConnection(connectionString);
			sqlConnection.Open();

			using SqlCommand sqlCommand = new SqlCommand(strQuery, sqlConnection);
			DataTable dataTable = new DataTable();

			// create data adapter
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
			// this will query your database and return the result to your datatable
			sqlDataAdapter.Fill(dataTable);
			sqlConnection.Close();
			sqlDataAdapter.Dispose();

			return dataTable;
		}

		public int Execute(string strQuery)
		{
			using SqlConnection sqlConnection = new SqlConnection(connectionString);
			sqlConnection.Open();

			using SqlCommand sqlCommand = new SqlCommand(strQuery, sqlConnection);
			int rowsAffected = sqlCommand.ExecuteNonQuery();

			sqlConnection.Close();

			return rowsAffected;
		}
		#endregion
	}
}