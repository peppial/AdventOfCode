using System.Text;
using AdventOfCode.Extensions;

namespace AdventOfCode._2026;

public class Day8(string[] lines) : IDay
{
    string seed="gwqjhscr";
    int passwordStart = 1591;
    int passwordLength = 16;

    //Seed: abcde
    //Password start: 60
    //Password length: 8
    //string seed="abcde";
    //int passwordStart = 60;
    //int passwordLength = 8;

    public long GetTotalPartA()
    {

        StringBuilder sb = new StringBuilder(seed);
        for(int i=0;i<100;i++)
        {
            string sbString = sb.ToString();
            string chars=sbString.Substring(i, i+1);
            sb.Append(new string(chars.Reverse().ToArray()));
            Console.WriteLine(sb.ToString());
            if(sbString.Length >= passwordStart + passwordLength)
                break;
        }
        Console.WriteLine(sb.ToString().Substring(passwordStart-1, passwordLength));
        return 0;
    }

    public long GetTotalPartB()
    {
        long start = passwordStart + 100000000000000;
        for(int i=0;i<passwordLength;i++)
            Console.Write(LetterAt(start + i));
        Console.WriteLine();
        return 0;
    }

    private char LetterAt(long position)
    {
        while(position > seed.Length)
        {
            long added = position - seed.Length;
            long n = (long)Math.Sqrt(2.0 * added);
            while(n * (n + 1) / 2 < added) n++;
            while(n * (n - 1) / 2 >= added) n--;

            long k = added - n * (n - 1) / 2;
            position = 2 * n - k;
        }
        return seed[(int)position - 1];
    }
}
