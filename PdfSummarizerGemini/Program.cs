using PdfSummarizerGemini.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddScoped<RagService>();
builder.Services.AddScoped<IGeminiService, GeminiService>();
builder.Services.AddScoped<IPdfService, PdfService>();
builder.Services.AddSingleton<IVectorStoreService, QdrantVectorStoreService>();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthorization();


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Gemini}/{action=Index}/{id?}");

app.Run();
