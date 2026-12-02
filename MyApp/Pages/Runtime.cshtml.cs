using System.Runtime.InteropServices;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MyApp.Pages;

public class RuntimeModel : PageModel
{
    public string Framework { get; private set; } = "";
    public string OS { get; private set; } = "";
    public string Architecture { get; private set; } = "";
    public string Machine { get; private set; } = "";
    public DateTimeOffset ServerTime { get; private set; }

    public void OnGet()
    {
        Framework = RuntimeInformation.FrameworkDescription;
        OS = RuntimeInformation.OSDescription;
        Architecture = RuntimeInformation.OSArchitecture.ToString();
        Machine = Environment.MachineName;
        ServerTime = DateTimeOffset.UtcNow;
    }
}
