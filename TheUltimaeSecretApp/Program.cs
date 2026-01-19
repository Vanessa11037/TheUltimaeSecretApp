using System.Net.Security;

namespace TheUltimaeSecretApp
{
    internal class Program
    {
        static string[] userNames = { "Pelle", "Stina", "Ali" };
        static string[] userPasswords = { "1234", "abcd", "qwerty" };
       

            static void Main(string[] args) 
            {
            Console.WriteLine("Hej");
            Thread.Sleep(5000);
            bool runProgram = true;
                 while  (runProgram)
                 {
                 Console.WriteLine(
                    "1. Logga in" +
                    "2. Lägg till användare" +
                    "3. Ändra lösenord" +
                    "4. Visa användarlista" +
                    "0. Avsluta");

                   if(int.TryParse(Console.ReadLine(), out int choice))
                   {

                    if (choice == 1)
                    {
                        LoggIn();
                    }
                    else if (choice == 0)
                    {
                        EndApplication();
                        runProgram = false;
                    }
                    else if (choice == 2)
                    {
                        AddUser();
                    }
                    else if (choice == 3)
                    {
                        ChangePassword();
                    }
                    else if (choice == 4) 
                    {
                        ShowUsers();
                    }
                    

                 }
                

                   else
                   {
                 
                   }
            }
            }
            static void AddUser()
            {
              
                Console.WriteLine("Hello from AddUser()");
            }


                static void LoggIn()
                {
            Console.WriteLine("Hello from Log in");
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

            Console.WriteLine("Basically hello to ShowUsers,BAKA >w<");
            }
        
            static void EndApplication()
            {
            Console.WriteLine("Hello from EndApplication");
            }
    }
    
}
