Console.ForegroundColor = ConsoleColor.Yellow;
Console.Write("\n  What is your name? ");
Console.ResetColor();
string name = Console.ReadLine() ?? "User";

Audio audio = new Audio();
audio.PlayGreeting();

User user = new User(name);
KeepSafe bot = new KeepSafe(user);
bot.Start();