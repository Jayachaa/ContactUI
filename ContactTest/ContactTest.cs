using System;
using System.Collections.Generic;
using System.Reflection;
using Contact.Bussines;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ContactTest
{
	[TestClass]
	public class ContactTest
	{
		[TestMethod]
		public void TestGetContacts()
		{
			// Arrange
			ContactBO contactBO = new ContactBO();

			// Act
			List<Contact.Model.Contact> contats = contactBO.GetContacts();

			// Assert
			Assert.IsNotNull(contats);
		}

		[TestMethod]
		public void TestInsert()
		{
			// Arrange
			ContactBO contactBO = new ContactBO();
			Contact.Model.Contact contact = new Contact.Model.Contact();
			contact.Id = 4;
			contact.Name = "Ram";
			contact.Age = 28;
			contact.Address = "Tanjore";

			// Act
			int nReturn = contactBO.Insert(contact);

			// Assert
			Assert.AreEqual(1, nReturn);
		}

		[TestMethod]
		public void TestUpdate()
		{
			// Arrange
			ContactBO contactBO = new ContactBO();
			Contact.Model.Contact contact = new Contact.Model.Contact();
			contact.Id = 5;
			contact.Name = "Dhivya";
			contact.Age = 35;
			contact.Address = "Try";

			int nReturn = contactBO.Insert(contact);

			contact.Address = "Chennai - palavakkam";

			// Act
			nReturn = contactBO.UpdateAddress(contact);

			// Assert
			Assert.AreEqual(1, nReturn);
		}

		[TestMethod]
		public void TestDelete()
		{
			// Arrange
			ContactBO contactBO = new ContactBO();
			Contact.Model.Contact contact = new Contact.Model.Contact();
			contact.Id = 6;
			contact.Name = "raja";
			contact.Age = 50;
			contact.Address = "pkm";

			int nReturn = contactBO.Insert(contact);

			// Act
			nReturn = contactBO.Delete(contact);

			// Assert
			Assert.AreEqual(1, nReturn);
		}
	}
}
