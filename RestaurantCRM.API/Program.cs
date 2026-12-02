using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using RestaurantCRM.BusinessLogic;
using RestaurantCRM.BusinessLogic.Services;
using RestaurantCRM.DataAccess;
using System.Text;
using RestaurantCRM.BusinessLogic.Abstractions;
var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

builder.Services.AddScoped<IRestaurantService, RestaurantService>();
builder.Services.AddDataAccess(builder.Configuration);
builder.Services.AddBusinessLogic();
builder.Services.AddControllers(options =>
{
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
    // Admin* (trừ AdminAuth) và ThongKe: chỉ nhân viên có JWT hợp lệ
    options.Conventions.Add(new RestaurantCRM.API.Helpers.ChiNhanVienConvention());
})
.AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
});
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "RestaurantCRM API", Version = "v1" });
});

// Cấu hình Authentication & JWT (khóa ký lấy từ appsettings "Jwt:Key"; môi trường thật hãy đổi khóa riêng)
var key = RestaurantCRM.API.Helpers.JwtHelper.KhoiTao(builder.Configuration);
builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(x =>
{
    x.RequireHttpsMetadata = false;
    x.SaveToken = true;
    x.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false,
        ValidateAudience = false
    };
});

var app = builder.Build();

// Bổ sung cột DANH_GIA.daXuLy cho CSDL cũ (chạy 1 lần, an toàn khi cột đã có).
// Phản hồi đã có câu trả lời được coi là đã xử lý.
app.Services.EnsureSchemaPatches(app.Logger);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
