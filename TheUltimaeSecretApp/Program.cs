using System.Net.Security;

namespace TheUltimaeSecretApp
{
    internal class Program
    {
        static string[] userNames = { "Pelle", "Stina", "Ali" };
        static string[] userPasswords = { "1234", "abcd", "qwerty" };
        //Utanför MAIN

       // static void Main(string[] args)
      //  {
       //     int count = 0;
       //     while(count < userNames.Length)
        //    {
          //      Console.WriteLine("Hell World!" + userNames[count]);
         //   }
          //  Console.WriteLine("Help World!");

            static void Main(string[] args) 
            {
                 AddUser();
                 ShowUsers();
            }
            static void AddUser()
            {
              
                Console.WriteLine("Hello from AddUser()");
            }
          
            static void ChangePassword()
            {
            Console.WriteLine("Hello from ChangePassword");
            }

            static void ShowUsers()
            {
            int i = 0;
            while(i < userNames.Length) 
            {
                Console.WriteLine(userNames[i].ToUpper());
                i++;
            }

            Console.WriteLine();
            }

            static void EndApplication()
            {
            Console.WriteLine("Hello from EndApplication");
            }
    }
    
}
