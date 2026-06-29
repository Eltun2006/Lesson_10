namespace Lesson_10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Array arr = new Array();
            arr.Arry = new int[] { 3, 7, 1, 9, 2, 3 ,2};

            Console.WriteLine(arr.Less(5));
            Console.WriteLine(arr.Greater(5));

            Console.WriteLine("Cüt ədədlər:");
            arr.ShowEven();   // 2, 4, 6, 8

            Console.WriteLine("Tək ədədlər:");
            arr.ShowOdd();

            Console.WriteLine(arr.CountDistinct());

            Console.WriteLine(arr.EqualToValue(3));
        }
    }
}
