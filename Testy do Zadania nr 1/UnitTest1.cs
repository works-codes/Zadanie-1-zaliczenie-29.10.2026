using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Zadania;

namespace Zadania.Tests
{
    [TestClass]
    public class PasswordValidatorTests
    {
        private PasswordValidator _validator;

        [TestInitialize]
        public void Setup()
        {
            _validator = new PasswordValidator();
        }
        [TestMethod]
        [DataRow("Haslo123")]
        [DataRow("Abcdefg1")]
        [DataRow("DlugieHaslo2026!")]
        public void ValidateMyApp_ValidPassword_ReturnsTrue(string password)
        {
            // Act
            bool result = _validator.ValidateMyApp(password);

            //Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        [DataRow(null)]
        [DataRow("")]
        [DataRow("         ")]
        public void ValidateMyApp_NullEmptyOrWhitespace_ReturnsFalse(string password)
        {
            // Act
            bool result = _validator.ValidateMyApp(password);

            // Assert
            Assert.IsFalse(result);
        }
        [TestMethod]
        [DataRow("Ab1")]
        [DataRow("Haslo12")]
        public void ValidateMyApp_ToShortPassword_ReturnsFalse(string password)
        {
            // Act
            bool result = _validator.ValidateMyApp(password);

            // Assert
            Assert.IsFalse(result);
        }
        [TestMethod]
        public void ValidateMyApp_MissingDigit_ReturnsFalse()
        {
            // Act
            bool result = _validator.ValidateMyApp("HasloBezCyfr");

            // Assert
            Assert.IsFalse(result);
        }
        [TestMethod]
        public void ValidateMyApp_MissingLowercase_ReturnFalse()
        {
            // Act
            bool result = _validator.ValidateMyApp("HASLO1234");

            // Asert
            Assert.IsFalse(result);
        }
        public void TestMethod1()
        {
        }
    }
}
