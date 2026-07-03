using System;
using System.Collections.Generic;
using System.Text;

namespace TTL
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cache<string, string> tokenCache = new Cache<string, string>(TimeSpan.FromSeconds(2));
            tokenCache.Set("session_1", "SecretTokenABC");
            try
            {
                string value = tokenCache.Get("session_1");
                Console.WriteLine($"[Get] Successfully retrieved: {value}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Error] Get failed: {ex.Message}");
            }
            if (tokenCache.TryGet("session_1", out string? tryValue))
            {
                Console.WriteLine($"[TryGet] Successfully retrieved: {tryValue}");
            }
            else
            {
                Console.WriteLine("[TryGet] Failed to retrieve item.");
            }
        }
    }
}