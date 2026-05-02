using System;

namespace tpmodul6_103082400035
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                SayaTubeVideo video = new SayaTubeVideo("Tutorial Design By Contract - Alif Akbar");

                video.IncreasePlayCount(5000000);
                video.PrintVideoDetails();

                Console.WriteLine();

                for (int i = 0; i < 100; i++)
                {
                    video.IncreasePlayCount(10000000);
                }

                video.PrintVideoDetails();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            Console.ReadLine();
        }
    }
}