using System.Text.RegularExpressions;
public class Kata
{
    public static long FindNextSquare(long num)
    {
        // decimal square = Sqrt(num);
        //
        // double flooredSquare = Math.Round((double)square);
        //
        // decimal newSquare = square + 1;
        // return (decimal)flooredSquare == square  ? Convert.ToInt64(Pow(newSquare, 2)) : -1;
        
        
        ///
        /// Smart solution from Code wwars
        /// 
        long r = (long)Math.Sqrt(num);
        if (r * r != num)
            return -1;
        return ((r + 1) * (r + 1));
    }

    public static decimal Sqrt(decimal x, decimal? guess = null)
    {
        var ourGuess = guess.GetValueOrDefault(x / 2m);
        var result = x / ourGuess;
        var average = (ourGuess + result) / 2m;

        if (average == ourGuess) // This checks for the maximum precision possible with a decimal.
            return average;
        else
            return Sqrt(x, average);
    }
    
    private static decimal Pow(decimal value, int power) {
        if(power == 0) return 1.0M;
        var ret = value;
        if(power > 0) {
            for(var _ = 1; _ < power; _++) ret *= value;
        } else {
            for(var _ = 0; _ <= -power; _++) ret /= value;
        }
        return ret;
    }

}

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine(Kata.FindNextSquare(1477367921342241009));
    } 
}