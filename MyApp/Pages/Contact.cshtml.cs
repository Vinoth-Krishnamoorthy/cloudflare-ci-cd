using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MyApp.Pages;

public class ContactModel : PageModel
{
    [BindProperty, Required, StringLength(80)]
    public string Name { get; set; } = "";

    [BindProperty, Required, StringLength(1000)]
    public string Message { get; set; } = "";

    public bool Submitted { get; private set; }

    public void OnGet() { }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        // Container disk is ephemeral: persist to R2/KV/a database in a real app.
        Submitted = true;
        return Page();
    }
}
