using System.Media;

internal class Program
{
    private static void Main(string[] args)
    {
        SoundPlayer player = new SoundPlayer("greetings.wav");
        player.PlaySync(); // ← waits for audio to finish before continuing
    }
}