using AgentDemo.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<ProductStore>();
builder.Services.AddHttpClient<ProductAgent>(client =>
{
    var url = builder.Configuration["Ollama:BaseUrl"]
        ?? "http://localhost:11434/";
    client.BaseAddress = new Uri(url);
    client.Timeout = TimeSpan.FromMinutes(3);
});

var app = builder.Build();
app.Services.GetRequiredService<ProductStore>().Initialize();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Agent}/{action=Index}/{id?}");
app.Run();
