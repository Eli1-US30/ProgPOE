using System.Media;

public class Audio
{
    public void PlayGreeting()
    {
#pragma warning disable CA1416
        SoundPlayer player = new SoundPlayer("greetings.wav");
        player.PlaySync();
#pragma warning restore CA1416
    }
}