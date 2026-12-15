using EuFuiEncontrado.Mvc.Content;
using EuFuiEncontrado.Mvc.Data;
using EuFuiEncontrado.Mvc.Repositories;
using EuFuiEncontrado.Mvc.Security;
using EuFuiEncontrado.Mvc.Services.Guide;
using EuFuiEncontrado.Mvc.Media;
using Google.Cloud.Storage.V1;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

var port = Environment.GetEnvironmentVariable("PORT");

Console.WriteLine($"HEROKU PORT: {port ?? "NÃO DEFINIDA"}");

if (int.TryParse(port, out var portNumber))
{
    builder.WebHost.ConfigureKestrel(options =>
    {
        options.ListenAnyIP(portNumber);
    });
}

builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<MarkdownContentRenderer>();
builder.Services.AddAntiforgery(options => options.HeaderName = "RequestVerificationToken");

builder.Services.Configure<AdminCredentialOptions>(
    builder.Configuration.GetSection(AdminCredentialOptions.SectionName));
builder.Services.AddScoped<AdminAuthenticationService>();
builder.Services.AddScoped<IPasswordHasher<AdminAccount>, PasswordHasher<AdminAccount>>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/admin/login";
        options.AccessDeniedPath = "/admin/login";
        options.Cookie.Name = "__Host-EuFuiEncontrado.Admin";
        options.Cookie.Path = "/";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.SlidingExpiration = true;
        options.ExpireTimeSpan = TimeSpan.FromMinutes(45);
    });
builder.Services.AddAuthorization();
builder.Services.AddFirestore(builder.Configuration);
builder.Services.Configure<MediaStorageOptions>(builder.Configuration.GetSection(MediaStorageOptions.SectionName));
builder.Services.AddSingleton(_ =>
{
    var credential = GoogleCloudCredentialFactory.Create();
    return StorageClient.Create(credential);
});
builder.Services.AddScoped<IMediaStorageService, GoogleCloudMediaStorageService>();

builder.Services.AddScoped<IArticleRepository, ArticleRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IQuestionRepository, QuestionRepository>();
builder.Services.AddScoped<IAnalyticsRepository, AnalyticsRepository>();
builder.Services.AddSingleton<IGuideFlowService, GuideFlowService>();
builder.Services.AddScoped<IGuideRecommendationService, GuideRecommendationService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
