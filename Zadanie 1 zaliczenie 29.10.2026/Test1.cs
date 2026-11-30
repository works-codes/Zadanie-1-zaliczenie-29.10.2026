using System;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
//Nie wiadomo czy porzebne
using static Microsoft.VisualStudio.TestPlatform.TestHost.Program;

[TestClass]
public class PasswordValidator
{
    //Prawdopodobnie powoduje błędy
    /*public (string, string, string, string) przekarzCzteryZmienne(string pierwsza, string druga, string trzecia, string czwarta)
    {
        return (pierwsza, druga, trzecia, czwarta);
    }
    public (string, string, string, string) przekarzCzteryZmienne2(string pierwsza, string druga, string trzecia, string czwarta)
    {
    return (pierwsza, druga, trzecia, czwarta);
    }*/

    [TestMethod]
    [DataRow("Admin12345")]
    [DataRow("Admin1234")]
    [DataRow("Admin123")]
    [DataRow("Admin12")]
    [DataRow("Admin1")]

    //public void ValidateMyApp(string password)
    //{
    //    if (string.IsNullOrEmpty(password) || password.Length < 8)
    //    {
    //        //Wcześniejsze pobieranie danych
    //        //przekarzCzteryZmienne(false.ToString(), false.ToString(), false.ToString(), false.ToString());
    //        string hasDigit = password.Any(char.IsDigit).ToString();
    //        string hasUpper = password.Any(char.IsUpper).ToString();
    //        string hasLower = password.Any(char.IsLower).ToString();
    //        //Wcześniejsze pobieranie danych
    //        //przekarzCzteryZmienne2(hasDigit, hasUpper, hasLower, password);
    //        /*Lina ta plus 2 nie była pierwotnie urzyta,
    //        jest to linia która została dopisana aby rozwiązać problem z błędem*/
    //        //return password;
    //    }
    //    //Wcześniejsza wersja
    //    /* public (string, string, string, string) wypiszCzteryDaneDoZmiennych()
    //     {
    //         string hasDigit = przekarzCzteryZmienne2().Item1;
    //         string hasUpper = przekarzCzteryZmienne2().Item2;
    //         string hasLower = przekarzCzteryZmienne2().Item3;
    //         string password = przekarzCzteryZmienne2().Item4;
    //         return (hasDigit, hasUpper, hasLower, password);
    //     }*/
    //    //Zakomętowane prawdopodobnie nie popawne
    //}
    public class /*checkingPasswordClass :*/ ValidateMyApp(/*przekarzCzteryZmienne2.Item4*/string password/*Powoduje dodatkowe błędy, nie było pierwotnie urzyte*/) {
        // === 1. ARRANGE (Przygotowanie) ===
        string actualPassword = ValidateMyApp(password);
        //Linia poniżej powoduje 3 dodatkowe błędy jeśłi jest odkomętowana.
        //return actualPassword;
        PasswordValidator checkingPassword = new PasswordValidator();
        // === 2. ACT (Działanie) ===
        //Wersja pierwotna numer tej lini plus 1 wersja sprawdzająca numer tej lini, plus 2
        //string actualPassword = ValidateMyApp(password);
        //string password = "";
        //int actualPasswordLenght = actualPassword.Length;
        // === 3. ASSERT (Asercja) ===
        //Tymczasowo zakomętowane dopuki nie rozwąże innych błędów
        //Assert.AreEqual(8, actualPasswordLenght, "Hasło powinno mieć długość 8");
    }

}
