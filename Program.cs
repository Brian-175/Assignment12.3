class Program
{
    public static void Main(string[] args)
    {
        string s = "abbaca";
        Console.WriteLine(s);

        Console.WriteLine(RemoveDuplicates(s));

    }

    public static string RemoveDuplicates(string s)
    {
        
        
        while (true)
        {
            bool removed = false;
            
            for (int i = 0; i < s.Length - 1; i++)
            {
                if (s[i] == s[i + 1])
                {
                    s = s.Remove(i, 2);
                    removed = true;
                    
                }
            }
            if (removed == false)
            {
                return s;
            }           

           

        }
    }
}
