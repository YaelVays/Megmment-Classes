using MegmmentClasses.Core;
using MegmmentClasses.Core.Repositories;
using MegmmentClasses.Core.Services;
using MegmmentClasses.Data;
using MegmmentClasses.Data.Repositories;
using MegmmentClasses.Service;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// --- 1. הוספת שירותים בסיסיים ---
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// --- 2. הגדרת Swagger (כולל תמיכה בטוקן וב-TimeOnly) ---
builder.Services.AddSwaggerGen(options =>
{
    // תמיכה בפורמט זמן
    options.MapType<TimeOnly>(() => new OpenApiSchema
    {
        Type = "string",
        Example = new Microsoft.OpenApi.Any.OpenApiString("10:30")
    });

    // הגדרת כפתור ה-Authorize
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "נא להזין את הטוקן בלבד (ללא המילה Bearer)"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

// --- 3. הגדרת CORS ---
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLovable", policy =>
    {
        policy.WithOrigins("http://localhost:8080") // הוסף כאן כתובות נוספות של ה-Frontend במידת הצורך
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// --- 4. הגדרת אימות (Authentication) עם JWT ---
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = context =>
        {
            Console.WriteLine("Token failed: " + context.Exception.Message);
            return Task.CompletedTask;
        }
    };
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["JWT:Issuer"],
        ValidAudience = builder.Configuration["JWT:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"]!))
    };
});

// --- 5. הזרקת תלויות (Dependency Injection) ---

// שירותי אימות (חשוב!)
builder.Services.AddScoped<IAuthService, AuthService>();

// שירותים ורפוזיטוריז
builder.Services.AddScoped<ICourseService, CourseService>();
builder.Services.AddScoped<ICourseRepository, CourseRepository>();

builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<IStudentRepository, StudentRepository>();

builder.Services.AddScoped<ITeacherService, TeacherService>();
builder.Services.AddScoped<ITeacherRepository, TeacherRepository>();

// תשתיות
builder.Services.AddAutoMapper(typeof(MappingProfile));
builder.Services.AddDbContext<DataContext>();

var app = builder.Build();

// --- 6. הגדרת ה-Pipeline (סדר הפעולות קריטי!) ---

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// CORS חייב לבוא לפני Authentication ו-Authorization
app.UseCors("AllowLovable");

app.UseAuthentication(); // מי אתה?
app.UseAuthorization();  // מה מותר לך לעשות?

app.MapControllers();

app.Run();