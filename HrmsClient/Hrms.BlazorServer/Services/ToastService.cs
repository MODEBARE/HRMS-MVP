public class ToastService
{
    public event Func<string, string, Task>? OnShow;

    public async Task ShowSuccess(string message)
    {
        if (OnShow != null)
            await OnShow.Invoke("success", message);
    }

    public async Task ShowError(string message)
    {
        if (OnShow != null)
            await OnShow.Invoke("danger", message);
    }
}