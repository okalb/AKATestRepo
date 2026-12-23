using System.ComponentModel.DataAnnotations;
using Forecast.Web.Models;
using Forecast.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Forecast.Web.Pages;

/// <summary>Shows synthetic attendance evidence and starts a bounded progressive investigation.</summary>
public class IndexModel(SampleDataService data, StateStore store, Pipeline pipeline) : PageModel
{
    /// <summary>The selected synthetic observation date.</summary>
    [BindProperty]
    public DateOnly Date { get; set; } = new(2026, 11, 18);

    /// <summary>The analytical business question, treated as untrusted input by each agent.</summary>
    [BindProperty, Required, StringLength(1000)]
    public string Question { get; set; } = "What might explain the attendance variance, and what should data scientists investigate?";

    /// <summary>The fixture exposed for deterministic evidence inspection.</summary>
    public IReadOnlyList<AttendanceDay> Days => data.Days;

    /// <summary>Only the current participant's investigations, or all investigations for a coach.</summary>
    public IReadOnlyList<Investigation> Investigations => store.Read(database => database.Investigations
        .Where(item => User.IsInRole("Coach") || item.Owner == User.Identity!.Name)
        .OrderByDescending(item => item.Id).Take(20).ToArray());

    /// <summary>Displays the investigation dashboard.</summary>
    public void OnGet() { }

    /// <summary>Runs a real Foundry investigation; an error never produces a fabricated recommendation.</summary>
    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return Page();
        try
        {
            var evidence = Analytics.Build(data.Days, Date);
            var result = await pipeline.RunAsync(User.Identity!.Name!, Question, evidence, cancellationToken);
            return RedirectToPage("/Investigation", new { id = result.Id });
        }
        catch (InvalidDataException error)
        {
            ModelState.AddModelError(string.Empty, error.Message);
            return Page();
        }
    }
}
