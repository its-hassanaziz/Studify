namespace Studify.Services;

// Ensures only one custom StudifySelect dropdown menu stays open at a time per Blazor circuit.
public sealed class StudifySelectCoordinator
{
    public event Action<object>? OnOpened;

    public void NotifyOpened(object sender) => OnOpened?.Invoke(sender);
}
