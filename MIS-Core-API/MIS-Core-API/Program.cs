using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MIS_Core_API;
using MIS_Core_API.DB;
using MIS_Core_API.Helpers;
using MIS_Core_API.Services;
using MIS_Core_API.Services.Interfaces;
using Newtonsoft.Json.Serialization;
using System.Net;
using System.Reflection;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
//add services to the container.
//enable CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowOrigin", options => options.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});
//JSON serializer
builder.Services.AddControllers().AddNewtonsoftJson(options =>
    options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore).AddNewtonsoftJson(options =>
    options.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver());
//AutoMapper config
builder.Services.AddAutoMapper(options => options.AddProfile<MappingProfile>());
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "MIS-Core-API", Version = "v1" });
    //set comments path for the Swagger UI
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFile));
});
//configure DBContext
builder.Services.AddDbContext<MISCoreDBContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DBConnection")));
//configure strongly typed app settings
var appSettingSection = builder.Configuration.GetSection("AppSettings");
builder.Services.Configure<AppSettings>(appSettingSection);
//configure JWT authentication
AppSettings? appSettings = appSettingSection.Get<AppSettings>() ?? throw new InvalidOperationException("AppSettings configuration section is missing or invalid.");
//safely access the Secret property
var key = Encoding.ASCII.GetBytes(appSettings.Secret);
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false,
        ValidateAudience = false
    };
});
//configure dependency injection (DI) for application services
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IDepartmentService, DepartmentService>();
builder.Services.AddScoped<INationalofficeService, NationalofficeService>();
builder.Services.AddScoped<IExternalofficeService, ExternalofficeService>();
builder.Services.AddScoped<IDivisionService, DivisionService>();
builder.Services.AddScoped<ISchoolService, SchoolService>();
builder.Services.AddScoped<IJobRequestService, JobRequestService>();
builder.Services.AddScoped<IPersonUserService, PersonUserService>();
builder.Services.AddScoped<INotificationService, NotificationService>();

var app = builder.Build();
app.UseCors("AllowOrigin");
//configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "MIS-Core-API v1");
        options.RoutePrefix = string.Empty;
    });
    IdentityModelEventSource.ShowPII = true;        //enable detailed logging for authentication
}
app.UseStatusCodePages(async context =>
{
    //return a custom JSON response for error 401 and 403
    if (context.HttpContext.Response.StatusCode == (int)HttpStatusCode.Unauthorized)
    {
        context.HttpContext.Response.ContentType = "application/json";
        await context.HttpContext.Response.WriteAsync("{\"error\":\"Unauthorized access. Please provide appropriate user access or credentials.\"}");
    }
    if (context.HttpContext.Response.StatusCode == (int)HttpStatusCode.Forbidden)
    {
        context.HttpContext.Response.ContentType = "application/json";
        await context.HttpContext.Response.WriteAsync("{\"error\":\"Forbidden access. Please obtain appropriate access permission.\"}");
    }
});
/*app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "Files/Attachments")),
    RequestPath = "/Files/Attachments"
});
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "Files/Documents")),
    RequestPath = "/Files/Documents"
});
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "Files/Users")),
    RequestPath = "/Files/Users"
});*/
app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<AccesTokenValidationMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.MapControllers();
app.Run();