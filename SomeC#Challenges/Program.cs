namespace SomeC_Challenges
{
    internal class Program
    {
        public static void CheckAdmission(int age, bool hasInvite)
        {
            if (age >= 18 && hasInvite)
            {
                Console.WriteLine("Welcome! Enjoy the event.");
            }
            else if (age >= 18 && !hasInvite)
            {
                Console.WriteLine("Access Denied: Missing invitation.");
            }
            else
            {
                Console.WriteLine("Access Denied: Too young.");
            }
        }

        static void Main(string[] args)
        {
            Console.Write("Please enter your age: ");
            int age = Convert.ToInt32(Console.ReadLine());

            bool hasInvite;

            while (true)
            {
                Console.Write("Do you have an invite? (Y/N): ");
                string hasInviteInput = Console.ReadLine().ToUpper();

                if (hasInviteInput == "Y")
                {
                    hasInvite = true;
                    break;
                }
                else if (hasInviteInput == "N")
                {
                    hasInvite = false;
                    break;
                }

                Console.WriteLine("Please enter Y or N.");
            }

            CheckAdmission(age, hasInvite);
        }
    }
}