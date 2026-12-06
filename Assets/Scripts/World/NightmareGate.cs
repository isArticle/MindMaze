public class NightmareGate : MazeGate
{
    public void Seal() // kâbus odasının kapısını kapatır
    {
        StartCoroutine(Close());
    }

    public void Release() // kâbus bitince kapıyı açar
    {
        StartCoroutine(Open());
    }
}
