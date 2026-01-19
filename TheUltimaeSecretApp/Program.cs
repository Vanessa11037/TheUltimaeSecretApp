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
                Console.WriteLine("Välj antingen 0 eller 1");



                   if(int.TryParse(Console.ReadLine(), out int choice))
                   {
                    Console.WriteLine("En riktig siffra ", choice);   //Skapade loop och de ända som man kan stoppa den är att stänga av programmet.
                   
                    if (choice == 1)
                    {
                        Console.WriteLine("Du valde 1 men loopen är inte över");
                    } 
                    else if (choice == 0)
                    {
                        runProgram = false;
                    }
                    Console.WriteLine("Du lyckades ta dig ur loopen! Hejdå!");
                   }
                

                   else
                   {
                    Console.WriteLine("Välj i menyn");
                   }
            }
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
