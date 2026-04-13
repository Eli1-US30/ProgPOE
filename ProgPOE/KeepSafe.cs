public class KeepSafe
{
    private User _user;

    public KeepSafe(User user)
    {
        _user = user;
    }

    public void Start()
    {
        // ── ASCII ART ────────────────────────
        Console.ForegroundColor = ConsoleColor.DarkRed;
        Console.WriteLine(@"    __ __               _____       ____   
   / //_/__  ___  ____ / ___/____ _/ __/__ 
  / ,< / _ \/ _ \/ __ \\__ \/ __ `/ /_/ _ \
 / /| /  __/  __/ /_/ /__/ / /_/ / __/  __/
/_/ |_\___/\___/ .___/____/\__,_/_/  \___/ 
              /_/                          ");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine("  ============================================================");
        Console.WriteLine("       Welcome to the KeepSafe Bot!");
        Console.WriteLine("  ============================================================");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\n  Hello, {_user.Name}! I'm here to help you stay safe online.");
        Console.WriteLine("  Topics: passwords, phishing, virus, vpn, firewall");
        Console.WriteLine("  Type a question or 'exit' to quit.\n");
        Console.ResetColor();

        // ── CHAT LOOP ────────────────────────
        while (true)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"  {_user.Name}: ");
            Console.ResetColor();

            string input = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("  Bot: Please type something!\n");
                Console.ResetColor();
                continue;
            }

            input = input.ToLower().Trim();

            if (input == "exit")
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"\n  Bot: Goodbye {_user.Name}! Stay safe online!");
                Console.ResetColor();
                break;
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("  Bot: ");
            Console.ResetColor();
            Console.WriteLine(GetResponse(input));
        }
    }

    private string GetResponse(string input)
    {
        if (input.Contains("how are you"))
            return "I'm running securely, thank you for asking!\n";
        else if (input.Contains("thank you"))
            return "It is my pleasure. Enjoy the rest of your day!\n";
        else if (input.Contains("purpose") || input.Contains("what do you do"))
            return "I help you learn how to stay safe online and avoid cyber threats.\n";
        else if (input.Contains("password"))
            return "Use strong passwords with 12+ characters, mixing letters, numbers and symbols. Never reuse passwords!\n";
        else if (input.Contains("phishing"))
            return "Phishing is when attackers pretend to be trusted sources to steal your info. Never click suspicious links!\n";
        else if (input.Contains("virus") || input.Contains("malware"))
            return "Malware is malicious software. Always keep your antivirus updated and avoid downloading unknown files.\n";
        else if (input.Contains("vpn"))
            return "A VPN encrypts your internet connection, keeping your data private especially on public Wi-Fi.\n";
        else if (input.Contains("firewall"))
            return "A firewall monitors network traffic and blocks unauthorized access to your system.\n";
        else
            return $"I don't understand that yet, {_user.Name}. Try asking about passwords, phishing, malware, VPNs or firewalls.\n";
    }
}