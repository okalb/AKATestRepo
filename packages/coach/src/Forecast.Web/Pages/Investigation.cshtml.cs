using System.ComponentModel.DataAnnotations;
using Forecast.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Forecast.Web.Pages;

/// <summary>Shows permitted audit findings and enforces a separate data-scientist review.</summary>
public sealed class InvestigationModel(StateStore store, Pipeline pipeline) : PageModel
{
    /// <summary>The current investigation after ownership checks.</summary>
    public Models.Investigation Item { get; private set; } = null!;

    /// <summary>The human disposition, never a request to retrain.</summary>
    [BindProperty, Required]
    public string Decision { get; set; } = string.Empty;

    /// <summary>The reviewer's explicit rationale.</summary>
    [BindProperty, Required, StringLength(2000)]
    public string Notes { get; set; } = string.Empty;

    /// <summary>Loads one authorized case without exposing another participant's data.</summary>
    public IActionResult OnGet(int id)
    {
        var item = store.Read(database => database.Investigations.SingleOrDefault(item => item.Id == id));
        if (item is null) return NotFound();
        if (!User.IsInRole("Coach") && item.Owner != User.Identity!.Name) return Forbid();
        Item = item;
        return Page();
    }

    /// <summary>Accepts a coach review once, after all four validated stage handoffs.</summary>
    public IActionResult OnPost(int id)
    {
        if (!User.IsInRole("Coach")) return Forbid();
        var result = OnGet(id);
        if (result is not PageResult) return result;
        if (!ModelState.IsValid) return Page();
        try
        {
            pipeline.Review(id, User.Identity!.Name!, true, Decision, Notes);
            return RedirectToPage(new { id });
        }
        catch (InvalidDataException error)
        {
            ModelState.AddModelError(string.Empty, error.Message);
            return Page();
        }
    }
}
