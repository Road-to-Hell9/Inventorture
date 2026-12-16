using Inventorture.Data;
using Inventorture.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations;

namespace Inventorture.Pages;

public class IndexModel : PageModel
{
    private readonly InventoryContext _context;
    private readonly IAuthorizationService _authorization;

    public IndexModel(InventoryContext context, IAuthorizationService authorization)
    {
        _context = context;
        _authorization = authorization;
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
    
    public async Task<IActionResult> OnPostSaveAsync()
         {
             if (User.Identity?.IsAuthenticated != true)
                 return Unauthorized();
             var authorized = await _authorization.AuthorizeAsync(
                 User, "AdminOnly");
             if (!authorized.Succeeded)
                 return Forbid();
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
        if (User.Identity?.IsAuthenticated != true)
            return Unauthorized();
        var authorized = await _authorization.AuthorizeAsync(
            User, "AdminOnly");
        if (!authorized.Succeeded)
            return Forbid();
        if (!User.IsInRole("Admin"))
            return Forbid();
        var item = await _context.Items
            .FirstOrDefaultAsync(x => x.Id == id);

        if (item == null)
            return NotFound();

        _context.Items.Remove(item);

        await _context.SaveChangesAsync();

        return new JsonResult(new { success = true });
    }
    
    public async Task<IActionResult> OnPostQuantityAsync(
        [FromForm] int id,
        [FromForm] int quantity)
    {
        var authorized = await _authorization.AuthorizeAsync(
            User, "CanChangeQuantity");

        if (!authorized.Succeeded)
            return Forbid();

        if (quantity < 0)
            return BadRequest("Invalid quantity.");

        var item = await _context.Items
            .FirstOrDefaultAsync(x => x.Id == id);

        if (item == null)
            return NotFound();

        item.Quantity = quantity;

        await _context.SaveChangesAsync();

        return new JsonResult(new { success = true });
    }
}

public class ItemInput
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Position { get; set; } = string.Empty;

    [Range(0, 1_000_000)]
    public int Quantity { get; set; } = 1;
}