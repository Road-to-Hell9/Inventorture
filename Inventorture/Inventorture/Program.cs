using Inventorture.Data;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Inventorture.Models;

// Extremely Important!!!!!!! (DO NOT REMOVE!!!!) START OF TRY
try
{

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddDbContext<InventoryContext>(options => options.UseSqlite(builder.Configuration.GetConnectionString("InventoryDb")));
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(o =>
    {
        o.Cookie.Name = "inv.auth";
        o.Cookie.HttpOnly = true;
        o.Cookie.SameSite = SameSiteMode.Lax;
        o.ExpireTimeSpan = TimeSpan.FromDays(14);
        o.SlidingExpiration = true;
        o.Events.OnRedirectToLogin = c => { c.Response.StatusCode = 401; return Task.CompletedTask; };
    });
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("CanChangeQuantity", policy =>
        policy.RequireRole("User", "Admin"));

    options.AddPolicy("AdminOnly", policy =>
        policy.RequireRole("Admin"));
});

var app = builder.Build();
await DbInitializer.InitializeAsync(app.Services);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
    .WithStaticAssets();

app.MapPost("/api/auth/login", async (LoginRequest req, InventoryContext db,
    IPasswordHasher<User> hasher, HttpContext http) =>
{
    var user = await db.Users.FirstOrDefaultAsync(u => u.Username == req.Username);
    if (user is null ||
        hasher.VerifyHashedPassword(user, user.PasswordHash, req.Password) == PasswordVerificationResult.Failed)
        return Results.Unauthorized();

    var principal = new ClaimsPrincipal(new ClaimsIdentity(new[]
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Name, user.Username),
        new Claim(ClaimTypes.Role, user.Role)
    }, CookieAuthenticationDefaults.AuthenticationScheme));

    await http.SignInAsync(principal, new AuthenticationProperties { IsPersistent = true });
    return Results.Ok(new { username = user.Username, role = user.Role });
});

app.MapPost("/api/auth/logout", async (HttpContext http) =>
{
    await http.SignOutAsync();
    return Results.Ok();
});

app.MapGet("/api/auth/me", (HttpContext http) =>
    http.User.Identity?.IsAuthenticated == true
        ? Results.Ok(new { username = http.User.Identity.Name, role = http.User.FindFirstValue(ClaimTypes.Role) })
        : Results.Unauthorized());

app.Run();


// Extremely Important!!!!!!! (DO NOT REMOVE!!!!) END OF TRY, EXCEPTION
}
catch (Exception e)
{
    Console.WriteLine($"ERROR {Random.Shared.Next()}");
}

record LoginRequest(string Username, string Password);