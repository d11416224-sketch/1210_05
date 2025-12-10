namespace _1210_05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] grades = { 98, 75, 56, 88, 67 };

            string[] names = new string[5] { "A", "B", "C", "D", "E" };

            names[0] = "陳會安";
            names[1] = "江小魚";
            names[2] = "陳允傑";
            names[3] = "楊過";
            names[4] = "小龍女";

            //取出陣列下邊界
            int low = grades.GetLowerBound(0);

            //取出陣列上邊界
            int high = grades.GetUpperBound(0);

            string output = "";
            for (int i = low; i <= high; i++)
            {
                output += names[i] + "\t" + grades[i] + "\r\n";
            }
            Console.WriteLine(output);
        }
    }
}
