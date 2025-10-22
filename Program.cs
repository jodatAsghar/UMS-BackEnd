
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Diagnostics.Contracts;
using System.Text;
using System.Xml;
using UserManag.BLogic.AuthManagment;
using UserManag.BLogic.Helper;
using UserManag.BLogic.UMS;
using UserManag.EFModels;
using UserManag.Utils;
using UserManag.Utils.Settings;
using static Org.BouncyCastle.Math.EC.ECCurve;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddAutoMapper(typeof(Program).Assembly);
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen((options) =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Your API", Version = "v1" });
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT Authorization header using the Bearer scheme."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                          new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                {
                                    Type = ReferenceType.SecurityScheme,
                                    Id = "Bearer"
                                }
                            },
                            new string[] {}

                    }
                });
});

builder.Services.AddCors(policyBuilder =>
    policyBuilder.AddDefaultPolicy(policy =>
        policy.WithOrigins("*").AllowAnyHeader().AllowAnyHeader().AllowAnyMethod())
);



builder.Services.AddScoped<IBLAuth, BLAuth>();
builder.Services.AddScoped<IBLUser, BLUser>();
builder.Services.AddScoped<IBLGroup, BLGroup>();
builder.Services.AddScoped<IBLPermission, BLPermission>();
builder.Services.AddScoped<IHashingUtil, HashingUtil>();
builder.Services.AddScoped<IEmailUtil, EmailUtil>();
builder.Services.AddScoped<IBLDepartment, BLDepartment>();
builder.Services.AddScoped<IBLFileService, BLFileService>();
builder.Services.AddScoped<IBLDDHelper, BLDDLHelper>();


var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<UmsContext>(
options =>
    options.UseSqlServer(
       connectionString,
        x => x.UseNetTopologySuite()
    ));


builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).
                AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(builder.Configuration.GetSection("AuthSettings:JWTKey").Value)),
                        ValidateLifetime = true,
                        ValidateIssuer = false,
                        ValidateAudience = false
                    };
                });

builder.Services.Configure<AuthSettings>(builder.Configuration.GetSection("AuthSettings"));
builder.Services.Configure<SMTPServerSettings>(builder.Configuration.GetSection("SMTPGMAILServerSettings"));

try
{
    using (var scope = builder.Services.BuildServiceProvider().CreateScope())
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<UmsContext>();

        if (dbContext.Database.CanConnect())
        {
            var permissions = await dbContext.AppPermissions
                .Select(p => p.Name)
                .ToListAsync();

            builder.Services.AddAuthorization(options =>
            {
                foreach (var permission in permissions)
                {
                    options.AddPolicy(permission, policy =>
                        policy.RequireClaim("permissions", permission));
                }

                // Add default policies if needed
                if (!permissions.Contains("Admin"))
                {
                    options.AddPolicy("Admin", policy =>
                        policy.RequireClaim("permissions", "Admin"));
                }
            });
        }
    }
}
catch (Exception ex)
{
    // Log error and continue with default policies
    builder.Services.AddAuthorization(options =>
    {
        // Fallback to essential policies
        options.AddPolicy("Admin", policy =>
            policy.RequireClaim("permissions", "Admin"));
    });
}

//var app = builder.Build();

var app = builder.Build();

//app.UseMiddleware<ErrorHandlingMiddleware>();

app.UseCors();

app.UseStaticFiles();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
        options.RoutePrefix = "swagger"; // This makes it available at /swagger
    });

}
app.MapControllers();

app.Run();
