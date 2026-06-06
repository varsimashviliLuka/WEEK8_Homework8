namespace WEEK8_Homework8;

class Program
{
    static void Main(string[] args)
    {
        // Task 1
        var task1 = Task1(2, 27, 4);
        Console.WriteLine(task1.Count);
        
        // Task 2
        var task2 = Task2("AAABBABCACBAC");
        Console.WriteLine(task2);
        
        // Task 3
        var task3 = Task3("Some Random Text input1","Hello My Friend This Is Some Random Text input1");
        Console.WriteLine(task3);
        
        // Task 4
        var mylist = new List<bool>(){true,true,false,true,true,false};
        Task4(mylist);
        
        // Task 5
        Task5(12345);
        
        // Task 6
        var nums = new List<int>() {1,2,3,4,5,5 };
        var task6 = Task6(nums);
        Console.WriteLine(task6);

    }

    static List<int> Task1(int a, int b, int n)
    {
        var result = new List<int>();
        var found = false;
        var count = 0;
        while (!found)
        {
            count++;
            if (Math.Pow(count,n) >= a && Math.Pow(count,n) <= b){
                result.Add(count);
            }else if (Math.Pow(count, n) > b)
            {
                found = true;
            }
        }

        return result;
    }

    static int Task2(string pairs)
    {
        var result = 0;
        var pairs_list = pairs.GroupBy(x => x).ToList();
        foreach (var pair in pairs_list)
        {
            if (pair.Count() % 2 == 0)
            {
                result += pair.Count()/2;
            }
            else
            {
                result += (pair.Count() - 1) / 2;
            }
        }
        return result;
    }

    static string Task3(string input1,string input2)
    {

        var tocheck = input1;
        var result = "";
        for (var i = 0; i <= input1.Length; i++)
        {
            if (input2.EndsWith(tocheck))
            {
                result = tocheck;
                break;
            }
            else
            {
                result = "Invalid";
                tocheck = input1.Substring(i);
            }
        }
        
        return result;
    }

    static void Task4<T>(T input)
    {
        if (input is List<string> stringList)
        {
            foreach (var text in stringList)
            {
                Console.WriteLine(text.ToUpper());
            }
        }else if (input is List<int> intList)
        {
            var result = 0;
            foreach (var number in intList)
            {
                result += number;
            }
            Console.WriteLine(result);
        }else if (input is List<bool> boolList)
        {
            var first = boolList[0];
            var last = boolList[^1];
            var middle = new List<bool>();
            if (boolList.Count % 2 == 0)
            {
                middle.Add(boolList[boolList.Count/2]);
                middle.Add(boolList[boolList.Count/2-1]);
            }
            else
            {
                middle.Add(boolList[(boolList.Count-1) / 2]);
            }

            var result = $"First Element Is {first}\nLast Element Is {last}\nMiddle Element Is ";
            foreach (var b in middle)
            {
                result += $"{b} ";
            }
            Console.WriteLine(result);
        }
        

    }

    static void Task5(int input)
    {
        
       // ??????
    }

    static bool Task6(List<int> input)
    {
        var result = false;
        var groupped_input = input.GroupBy(x => x).ToList();
        foreach (var group in groupped_input)
        {
            if (group.Count() > 1)
            {
                result = true;
            }
        }

        return result;
    }
}