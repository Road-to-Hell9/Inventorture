using Inventorture.Data;
using Inventorture.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Inventorture.Pages;

public class IndexModel : PageModel
{
    private readonly InventoryContext _context;

    public IndexModel(InventoryContext context)
    {
        _context = context;
    }

    [BindProperty(SupportsGet = true)]
    public string? SearchTerm { get; set; }

    public IList<Item> Items { get; set; } = new List<Item>();

    public async Task OnGetAsync()
    {
        var query = _context.Items.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(SearchTerm))
        {
            query = query.Where(item =>
                EF.Functions.Like(item.Name, $"%{SearchTerm}%"));
        }

        Items = await query
            .OrderBy(item => item.Name)
            .ToListAsync();
        
        Items = await query.ToListAsync();

        Console.WriteLine($"Gefundene Einträge: {Items.Count}");
    }
    
    public async Task<IActionResult> OnGetSearchAsync(string? searchTerm)
    {
        var query = _context.Items.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(item =>
                EF.Functions.Like(item.Name, $"%{searchTerm}%"));
        }

        var items = await query
            .OrderBy(item => item.Name)
            .ToListAsync();

        return Partial("_ItemResults", items);
    }
    
}