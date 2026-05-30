namespace LibraryApp.Services;

public static class AppEvents
{
    public static event Action DataChanged;
    public static void NotifyDataChanged() => DataChanged?.Invoke();
}