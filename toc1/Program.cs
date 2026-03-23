using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter binary string: ");
        string input = Console.ReadLine();

        string state = "q0";

        foreach (char c in input)
        {
            switch (state)
            {
                case "q0":
                    if (c == '0') state = "q0";
                    else if (c == '1') state = "q1";
                    break;

                case "q1":
                    if (c == '0') state = "q2";
                    else if (c == '1') state = "q1";
                    break;

                case "q2":
                    if (c == '0') state = "q0";
                    else if (c == '1') state = "q1";
                    break;
            }
        }

        if (state == "q2")
            Console.WriteLine("Accepted");
        else
            Console.WriteLine("Rejected");
    }
}