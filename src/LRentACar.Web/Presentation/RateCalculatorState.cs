namespace LRentACar.Web.Presentation;

// Scoped to the current Blazor circuit. Both navigation variants open one visible dialog host.
public sealed class RateCalculatorState
{
    public event Func<Task>? OpenRequested;
    public Task OpenAsync() => OpenRequested?.Invoke() ?? Task.CompletedTask;
}
