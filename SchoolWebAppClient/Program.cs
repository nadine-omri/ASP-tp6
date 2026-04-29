var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Injection HttpClient typé vers l'API
builder.Services.AddHttpClient("SchoolAPI", client =>
{
    client.BaseAddress = new Uri("https://localhost:7043/"); // Remplacer par l'URL de votre API
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Action de démarrage : GetAllSchools
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=SchoolClient}/{action=GetAllSchools}/{id?}");

app.Run();
