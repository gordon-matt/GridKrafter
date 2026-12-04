using GridKrafter.Demo.Blazor.Components;
using GridKrafter.Demo.Blazor.Widgets;
using Heroicsoft.NetForge.WebAssets;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddGridKrafter(options => DemoWidgets.Register(options.Widgets));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRequestLocalization(DemoCultures.Options());
app.UseAntiforgery();
app.MapStaticAssets();
app.MapEmbeddedContent(typeof(Dashboard).Assembly);
app.MapDemoCulture();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();