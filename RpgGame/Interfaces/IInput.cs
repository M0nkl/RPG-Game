namespace RpgGame.Interfaces
{
    public interface IInput
    {
        string ReadLine();
        ConsoleKeyInfo ReadKey(bool intercept = false);
    }
}
