using Demo.EmployeeEqualityComparer;

namespace Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Swap Example
            //int x = 10, y = 20;
            //Console.WriteLine($"X => {x}, Y => {y}");
            //Helper<int>.Swap(ref x, ref y);
            //Console.WriteLine("===== After Swapping =====");
            //Console.WriteLine($"X => {x}, Y => {y}");
            #endregion

            #region linear Search
            //int[] numbers = [1, 3, 5, 4, 2, 6, 9, 7];
            //int index = Helper<int>.LinearSearch(numbers, 5);
            //Console.WriteLine(index);

            Employee[] employees =
            [
                new Employee(1,"Ahmed",5000),
                new Employee(2,"Ali",3000),
                new Employee(3,"Aya",7000)
            ];

            int index = Helper<Employee>.LinearSearch(employees, new Employee(3, "Aya", 7000), new EmployeeIdComparer());
            Console.WriteLine(index);
            #endregion

            #region Bubble Sort
            //int[] numbers = [1, 3, 5, 4, 2, 6, 9, 7];
            //Helper<int>.BubbleSort(numbers);

            //foreach (var number in numbers)
            //{
            //    Console.WriteLine(number);
            //}
            #endregion
        }
    }
}
