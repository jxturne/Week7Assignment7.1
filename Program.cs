using System.Text;
namespace Week7Assignment7._1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int[] grades = { 98, 87, 92, 78, 85, 63 };
            Console.WriteLine("Unsorted Grades");
            foreach (var grade in grades)
            {
                Console.Write(grade + " ");
            }


            SelectionSortGrade(grades);
            Console.WriteLine("\nSorted Grades: ");
            foreach (var grade in grades)
            {
                Console.Write(grade + " ");
            }

            Console.WriteLine("\nAlternate String: ");
            Console.WriteLine(AlternateString(new string[] { "abc" }, new string[] { "pqr" }));


        }
        public static void SelectionSortGrade(int[] grades)
        {
            for (int i = 0; i < grades.Length; i++)
            {
                int indexMin = i;

                for (int j = i + 1; j < grades.Length; j++)
                {
                    if (grades[j] < grades[indexMin])
                    {
                        indexMin = j;
                    }

                }
                if (indexMin != i)
                {
                    int temp = grades[i];
                    grades[i] = grades[indexMin];
                    grades[indexMin] = temp;
                }
            }
        }

        public static string AlternateString(string[] s1, string[] s2)
        {
            StringBuilder result = new StringBuilder();
            for (int i = 0; i < s1.Length; i++)
            {
                if (i < s1.Length)
                {
                    result.Append(s1[i]);
                }
                if(i < s2.Length)
                {
                    result.Append(s2[i]);
                }
            }
            return result.ToString();
        }
    }
}

