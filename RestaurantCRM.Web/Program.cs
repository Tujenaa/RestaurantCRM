var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.Cookie.Name = ".RestaurantCRM.Customer.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.IdleTimeout = TimeSpan.FromMinutes(30);
});
builder.Services.AddSingleton<RestaurantCRM.Web.Services.MonAnService>();
builder.Services.AddScoped<RestaurantCRM.Web.Services.GioHangService>();
builder.Services.AddSingleton<RestaurantCRM.Web.Services.DonHangService>();
builder.Services.AddSingleton<RestaurantCRM.Web.Services.PhanHoiService>();
builder.Services.AddScoped<RestaurantCRM.Web.Services.KhaoSatService>();
builder.Services.AddScoped<RestaurantCRM.Web.Services.TaiKhoanService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<RestaurantCRM.Web.Services.ApiTokenHandler>();
builder.Services.AddHttpClient("ApiClient", c => {
    c.BaseAddress = new Uri(builder.Configuration["Api:BaseUrl"] ?? "http://localhost:5275");
})
// Gửi kèm JWT của khách đang đăng nhập cho mọi lời gọi API
.AddHttpMessageHandler<RestaurantCRM.Web.Services.ApiTokenHandler>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=TrangChu}/{action=Index}/{id?}");

app.Run();
