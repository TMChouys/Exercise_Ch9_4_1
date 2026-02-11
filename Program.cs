namespace Exercise_Ch9_4_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 建立物件實例
            Test std1 = new Test(78, 72);
            Test std2 = new Test(68, 84);
            // 指定成績資料
            std1.SetMid(88);
            std1.SetFinal(82);
            // 顯示平均成績
            Console.WriteLine("第1位平均成績: " + std1.GetAvg().ToString());
            int mid = std2.GetMid();
            int final = std2.GetFinal();
            Console.WriteLine("第2位平均成績: " + ((mid + final) / 2.0).ToString());
            Console.Read();
        }
    }
}
