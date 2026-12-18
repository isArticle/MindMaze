public static class InputGate
{
    public static bool IsBlocked => GameManager.IsOver || NotePanel.IsReading || PauseMenu.IsPaused; // oyun bitti, not okunuyor ya da menü açık: oyuncu girdileri durur
}
