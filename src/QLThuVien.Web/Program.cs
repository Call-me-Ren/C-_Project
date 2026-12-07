using QLThuVien.Web.BUS;
using QLThuVien.Web.Components;
using QLThuVien.Web.DAO;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// 3-Layer DI registration: DAO -> BUS
builder.Services.AddScoped<DbHelper>();
builder.Services.AddScoped<TheLoaiDAO>();
builder.Services.AddScoped<DauSachDAO>();
builder.Services.AddScoped<MuonSachDAO>();
builder.Services.AddSingleton<YeuCauMuonStore>();

builder.Services.AddScoped<TheLoaiBUS>();
builder.Services.AddScoped<DauSachBUS>();
builder.Services.AddScoped<MuonSachBUS>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
