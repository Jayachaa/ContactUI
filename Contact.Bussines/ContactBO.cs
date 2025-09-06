using System.Collections.Generic;
using System.Data;
using Contact.Data;

namespace Contact.Bussines
{
	public class ContactBO
	{
		#region Publics
		public List<Model.Contact> GetContacts()
		{
			string strQuery = "SELECT * FROM Contact";

			DatabaseConnector connector = new DatabaseConnector();
			DataTable table = connector.GetTable(strQuery);

			List<Model.Contact> contacts = new List<Model.Contact>();
			foreach(DataRow dataRow in table.Select())
			{
				Model.Contact contact = new Model.Contact();
				contact.Id = (int) dataRow.ItemArray[0];
				contact.Name = (string) dataRow.ItemArray[1];
				contact.Age = (int) dataRow.ItemArray[2];
				contact.Address = (string) dataRow.ItemArray[3];

				contacts.Add(contact);
			}

			return contacts;
		}

		public int Insert(Model.Contact contact)
		{
			string strQuery = $"insert into Contact values({contact.Id}, '{contact.Name}', {contact.Age}, '{contact.Address}')";

			DatabaseConnector connector = new DatabaseConnector();
			return connector.Execute(strQuery);
		}

		public int UpdateAddress(Model.Contact contact)
		{
			string strQuery = $"update Contact set Address='{contact.Address}' where Id= {contact.Id}";

			DatabaseConnector connector = new DatabaseConnector();
			return connector.Execute(strQuery);
		}

		public int Delete(Model.Contact contact)
		{
			string strQuery = $"delete from Contact where Id= {contact.Id}";

			DatabaseConnector connector = new DatabaseConnector();
			return connector.Execute(strQuery);
		}
		#endregion
	}
}