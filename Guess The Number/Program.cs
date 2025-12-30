namespace Guess_The_Number
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var random = new Random();
            int answer = random.Next(1, 101);

            Console.WriteLine("Guess a number between 1 and 100:");

            int count = 1;

            while (true)
            {
                if (count > 10)
                {
                    Console.WriteLine("You already guessed 10 times");
                    break;
                }

                int guess = int.Parse(Console.ReadLine());

                if (guess < answer)
                {
                    Console.WriteLine("Too Low");
                }
                else if (guess > answer)
                {
                    Console.WriteLine("Too High");
                }
                else
                {
                    Console.WriteLine("Correct!");
                    break;
                }

                count++;
            }
        }
    }
}
