using System.ComponentModel.DataAnnotations;

namespace TheUltimaeSecretApp
{
    internal class Program
    {
        static string[] userNames = { "Pelle", "Stina", "Ali" };
        static string[] userPasswords = { "1234", "12345", "123456" };


        static void Main(string[] args)
        {
            Console.WriteLine("Hej, välkommen till The ULTIMATE secret APP!");

            Menu();

            bool runProgram = true;
            while (runProgram)
            {


                if (int.TryParse(Console.ReadLine(), out int choice))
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
                    else if (choice == 9)
                    {
                        Menu();
                    }

                }

                else
                {

                }
            }
        }
        // TODO inte klar AddUser()
        static void AddUser()
        {
            Console.WriteLine("Här kan du lägga till användare");
            Console.WriteLine("Skriv användarens namn: ");
            string name = Console.ReadLine();
            Console.WriteLine($"Skriv lösenorder för {name}: ");
            string password = Console.ReadLine();

            string[] tempNames = new string [userNames.Length + 1];
            string[] tempPassword = new string[userPasswords.Length + 1];
           

        }

        static void LoggIn()
        {
            Console.WriteLine("Inloggning my G");
            Console.Write("Namn: ");
            string name = Console.ReadLine();
            Console.Write("Lösenord: ");
            string password = Console.ReadLine();

            int i = 0;
            while (i < userNames.Length)
            {
                if (userNames[i] == name)
                {
                    if (userPasswords[i] == password)
                    {
                        Console.WriteLine("Är du " + name + " elle, Välkommen brorsan");
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Felaktigt lösenord");
                    }

                }
                i++;

            }

            if (Array.IndexOf(userNames, name) == -1)
            {
                Console.WriteLine("Inget sådant användarnamn hittades i listan. För att lägga till en användare, välj i menyn.");
            }

            Menu();
        }
        // TODO Inte klar ChangePassword()
        static void ChangePassword()
        {
            Console.WriteLine("Hello from ChangePassword");
        }

        static void ShowUsers()
        {
            int i = 0;
            while (i < userNames.Length)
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

        static void Menu()
        {
            Console.WriteLine(
                    "--------------------------\n" +
                    "1. Logga in \n" +
                    "2. Lägga till en användare \n" +
                    "3. Ändra lösenord \n" +
                    "4. Visa användarlista \n" +
                    "9. Visa menyn\n" +
                    "0. Avsluta \n" +
                    "--------------------------\n");
        }
    }

}