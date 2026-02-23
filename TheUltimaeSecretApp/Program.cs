namespace TheUltimaeSecretApp
{
    internal class Program
    {
        static string[] userNamesList = { "Pelle", "Stina", "Ali", "Vanessa" };
        static string[] userPasswordsList = { "1234", "12345", "123456", "67" };

        static void Main(string[] args)
        {
            Console.WriteLine("Välkommen");
            Menu();

            bool runRrogram = true;
            while (runRrogram)
            {
                if (int.TryParse(Console.ReadLine(), out int choice))
                {
                    if (choice == 1)
                    {
                        Console.Clear();
                        Console.WriteLine("Inloggningen \n");
                        LoggIn();
                    }
                    else if (choice == 2)
                    {
                        Console.Clear();
                        Console.WriteLine("Lägg till användare \n");
                        AddUser();
                    }
                    else if (choice == 3)
                    {
                        Console.Clear();

                        ChangePassword();
                    }
                    else if (choice == 4)
                    {
                        Console.Clear();
                        ShowUsers();
                    }
                    else if (choice == 5)
                    {
                        Console.Clear();
                        DeleteUser();
                    }
                    else if (choice == 9)
                    {
                        Menu();
                    }
                    else if (choice == 0)
                    {
                        runRrogram = false;
                    }
                }

                else
                {
                    Console.WriteLine("Något blev fel. Välj i menyn");
                }
            }
            Console.WriteLine("Hej då");
            Thread.Sleep(3000);
        }

        static void AddUser()
        {
            Console.WriteLine("Här kan du lägg till användare");
            Console.Write("Skriv användarens namn som du vill lägga till: ");
            string name = Console.ReadLine();
            Console.Write($"Skriv lösenordet för {name}: ");
            string password = Console.ReadLine();

            string[] tempNamesList = new string[userNamesList.Length + 1];
            string[] tempPasswordsList = new string[userPasswordsList.Length + 1];

            int i = 0;
            while (i < userNamesList.Length)
            {
                tempNamesList[i] = userNamesList[i];
                i++;
            }

            tempNamesList[tempNamesList.Length - 1] = name;

            userNamesList = tempNamesList;


            int j = 0;
            while (j < userPasswordsList.Length)
            {
                tempPasswordsList[j] = userPasswordsList[j];
                j++;
            }

            tempPasswordsList[tempPasswordsList.Length - 1] = password;

            userPasswordsList = tempPasswordsList;

            foreach (var post in userNamesList)
            {
                Console.WriteLine(post);
            }

            foreach (var post in userPasswordsList)
            {
                Console.WriteLine(post);
            }
        }

        static void ShowUsers()
        {
            int i = 0;
            while (i < userNamesList.Length)
            {
                Console.WriteLine(userNamesList[i].ToUpper());
                i++;
            }
        }

        static void LoggIn()
        {
            Console.WriteLine("Inloggning");
            Console.Write("Name: ");
            string name = Console.ReadLine();
            Console.Write("Lösenord: ");
            string password = Console.ReadLine();

            int i = 0;
            while (i < userNamesList.Length)
            {
                if (userNamesList[i] == name)
                {
                    if (userPasswordsList[i] == password)
                    {
                        Console.WriteLine("Välkommen " + name);
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Felaktigt lösenord");
                    }
                }
                i++;
            }

            if (Array.IndexOf(userNamesList, name) == -1)
            {
                Console.WriteLine("Inget sådant namn finns i listan. För att lägga till en användare, välj i menyn, tryck på nummer 9 för att se menyn.");
            }

            Menu();
        }

        static void ChangePassword()
        {
            Console.WriteLine("Byt lösenordet");
            Console.Write("Anvädarnam: ");
            string name = Console.ReadLine();

            int index = Array.IndexOf(userNamesList, name);

            if (index == -1)
            {
                Console.WriteLine("Användaren finns inte, BAKA!");
                return;
            }
        }

        static void DeleteUser()
        {
            string[] tempNamesList = new string[userNamesList.Length - 1];
            string[] tempPasswordsList = new string[userPasswordsList.Length - 1];

            Console.WriteLine("Här kan du lägga till en användare");
            Console.Write("Skriv användarens namn som du vill ta bort: ");
            string name = Console.ReadLine();

            int hit = Array.IndexOf(userNamesList, name);

            if (hit == -1)
            {
                Console.WriteLine("Namnet finns inte i listan.");
                return;
            }

            int i = 0;
            int j = 0;

            while (i < userNamesList.Length)
            {
                if (hit == i)
                {
                    i++;
                    continue;
                }

                tempNamesList[j] = userNamesList[i];

                i++;
                j++;
            }
            userNamesList = tempNamesList;


            i = 0;
            j = 0;

            while (i < userPasswordsList.Length)
            {
                if (hit == i)
                {
                    i++;
                    continue;
                }
                tempPasswordsList[j] = userPasswordsList[i];
                i++;
                j++;
            }
            userPasswordsList = tempPasswordsList;
        }

        static void Menu()
        {
            Console.WriteLine("" +
                    "\n\n------------------------ \n" +
                    "1. Logga in\r\n" +
                    "2. Lägg till användare\r\n" +
                    "3. Ändra lösenord\r\n" +
                    "4. Vissa användarlista\r\n" +
                    "5. Ta bort en användare \r\n" +
                    "9. Visa menyn\r\n" +
                    "0. Avsluta\r\n" +
                    "------------------------ \n\n");
        }
    }
}