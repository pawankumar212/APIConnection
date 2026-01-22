using APIConnect.CustomMiddleware;
using APIConnect.Data;
using APIConnect.Service;
using Ganss.XSS;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<MyDbContex>(option => option.UseSqlServer(builder.Configuration.GetConnectionString("defaultconnection")));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters()
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["AspSettings:Issuer"],
        ValidAudience = builder.Configuration["AspSettings:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["AspSettings:Token"]!)
            )
    };
});



builder.Services.AddScoped<IAuthServices, AuthServices>();

builder.Services.AddCors(options => {
            options.AddPolicy("AllowAngularApp", policy => {
                                                    policy.WithOrigins("http://localhost:4200").AllowAnyHeader() .AllowAnyMethod(); }); });
//builder.Services.AddSingleton<HtmlSanitizer>();
//builder.Services.AddApplicationInsightsTelemetry(builder.Configuration["ApplicationInsights:InstrumentationKey"]);
//Log.Logger = new LoggerConfiguration()
//    .WriteTo.Console()
//    .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
//    .CreateLogger();
//builder.Host.UseSerilog();

var app = builder.Build();

app.UseCors("AllowAngularApp");
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseMiddleware<XXSInject>();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
