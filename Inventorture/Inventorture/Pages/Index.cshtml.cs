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
    
    [BindProperty]
    public ItemInput Input { get; set; } = new ItemInput();
    
    public async Task<IActionResult> OnGetModalAsync(int? id)
    {
        Item item;

        if (id.HasValue)
        {
            item = await _context.Items
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id.Value);

            if (item == null)
                return NotFound();
        }
        else
        {
            item = new Item();
        }

        return Partial("_ItemModal", item);
    }
    
    public async Task<IActionResult> OnPostSaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Input.Name) ||
            string.IsNullOrWhiteSpace(Input.Position) ||
            Input.Quantity < 0)
        {
            return BadRequest("Invalid item data.");
        }

        if (Input.Id == 0)
        {
            var item = new Item
            {
                Name = Input.Name,
                Position = Input.Position,
                Quantity = Input.Quantity
            };

            _context.Items.Add(item);
        }
        else
        {
            var item = await _context.Items
                .FirstOrDefaultAsync(x => x.Id == Input.Id);

            if (item == null)
                return NotFound();

            item.Name = Input.Name;
            item.Position = Input.Position;
            item.Quantity = Input.Quantity;
        }

        await _context.SaveChangesAsync();

        return new JsonResult(new { success = true });
    }
    
    public async Task<IActionResult> OnPostDeleteAsync([FromForm] int id)
    {
        var item = await _context.Items
            .FirstOrDefaultAsync(x => x.Id == id);

        if (item == null)
            return NotFound();

        _context.Items.Remove(item);

        await _context.SaveChangesAsync();

        return new JsonResult(new { success = true });
    }
    
    public async Task<IActionResult> OnGetResultsAsync(string? searchTerm)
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

public class ItemInput
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Position  { get; set; } = string.Empty;
    public int Quantity { get; set; } = 1;
}