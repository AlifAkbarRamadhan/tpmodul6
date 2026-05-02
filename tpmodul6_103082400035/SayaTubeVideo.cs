using System;

namespace tpmodul6_103082400035
{
    public class SayaTubeVideo
    {
        private int id;
        private string title;
        private int playCount;

        public SayaTubeVideo(string title)
        {
            if (title == null || title.Length > 100)
            {
                throw new ArgumentException("Judul tidak valid (maks 100 karakter & tidak boleh null)");
            }

            Random random = new Random();
            this.id = random.Next(10000, 99999);
            this.title = title;
            this.playCount = 0;
        }

        public void IncreasePlayCount(int count)
        {
            if (count > 10000000 || count < 0)
            {
                throw new ArgumentException("Jumlah play count tidak valid");
            }

            try
            {
                checked
                {
                    playCount += count;
                }
            }
            catch (OverflowException)
            {
                Console.WriteLine("Terjadi overflow!");
            }
        }

        public void PrintVideoDetails()
        {
            Console.WriteLine("ID Video   : " + id);
            Console.WriteLine("Title      : " + title);
            Console.WriteLine("Play Count : " + playCount);
        }
    }
}