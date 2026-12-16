using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Rent_Lehenga_Project.Data;
using Rent_Lehenga_Project.Models;
using Rent_Lehenga_Project.Services;

var builder = WebApplication.CreateBuilder(args);

// Dynamic port binding for Cloud Deployments (Render/Railway/Koyeb)
var port = Environment.GetEnvironmentVariable("PORT") ?? "5000";
builder.WebHost.UseUrls($"http://+:{port}");

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
    });
builder.Services.AddScoped<IEmailService, EmailService>();

// Enable CORS for React Admin Panel & Frontends
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Configure PostgreSQL DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configure JWT Authentication
var jwtKey = builder.Configuration["Jwt:Key"] ?? "LehengaVerse_SuperSecret_Jwt_Security_Key_2026_!@#$%^&*()_+";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "LehengaVerseApi";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "LehengaVerseClients";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ValidateIssuer = true,
        ValidIssuer = jwtIssuer,
        ValidateAudience = true,
        ValidAudience = jwtAudience,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.FromMinutes(5)
    };
    options.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = context =>
        {
            var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
            logger.LogError(context.Exception, "JWT Authentication failed: {Message}", context.Exception.Message);
            return Task.CompletedTask;
        }
    };
});

// Configure Swagger/OpenAPI with JWT Bearer support
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Rent Lehenga API", Version = "v1" });
    
    // Add JWT Authentication button to Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter JWT token like: Bearer {your_token}"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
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
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Auto-apply pending migrations at startup & seed initial Admin if not exists
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    try
    {
        dbContext.Database.Migrate();
        logger.LogInformation("✅ Database migrations applied successfully.");

        // Ensure email verification & booking staging columns exist
        try
        {
            dbContext.Database.ExecuteSqlRaw(@"
                ALTER TABLE users ADD COLUMN IF NOT EXISTS is_email_verified boolean DEFAULT false;
                ALTER TABLE users ADD COLUMN IF NOT EXISTS email_verification_token varchar(255);
                ALTER TABLE users ADD COLUMN IF NOT EXISTS rejection_reason varchar(500);

                ALTER TABLE listings ADD COLUMN IF NOT EXISTS inventory_code varchar(50);
                ALTER TABLE listings ADD COLUMN IF NOT EXISTS garment_condition varchar(250);
                ALTER TABLE listings ADD COLUMN IF NOT EXISTS included_items_json text;

                ALTER TABLE bookings ADD COLUMN IF NOT EXISTS rental_amount decimal(10,2) DEFAULT 0.00;
                ALTER TABLE bookings ADD COLUMN IF NOT EXISTS delivery_address varchar(500);
                ALTER TABLE bookings ADD COLUMN IF NOT EXISTS customer_phone varchar(30);
                ALTER TABLE bookings ADD COLUMN IF NOT EXISTS bust_size decimal(5,2);
                ALTER TABLE bookings ADD COLUMN IF NOT EXISTS waist_size decimal(5,2);
                ALTER TABLE bookings ADD COLUMN IF NOT EXISTS skirt_length decimal(5,2);
                ALTER TABLE bookings ADD COLUMN IF NOT EXISTS tailoring_notes varchar(500);
                ALTER TABLE bookings ADD COLUMN IF NOT EXISTS rejection_reason varchar(500);
                ALTER TABLE bookings ADD COLUMN IF NOT EXISTS owner_approved_at timestamp with time zone;
                ALTER TABLE bookings ADD COLUMN IF NOT EXISTS alteration_notes varchar(500);
                ALTER TABLE bookings ADD COLUMN IF NOT EXISTS delivery_agent_name varchar(150);
                ALTER TABLE bookings ADD COLUMN IF NOT EXISTS dispatch_photo_url varchar(500);
                ALTER TABLE bookings ADD COLUMN IF NOT EXISTS delivered_photo_url varchar(500);
                ALTER TABLE bookings ADD COLUMN IF NOT EXISTS delivery_otp varchar(20);
                ALTER TABLE bookings ADD COLUMN IF NOT EXISTS dispatched_at timestamp with time zone;
                ALTER TABLE bookings ADD COLUMN IF NOT EXISTS delivered_at timestamp with time zone;
                ALTER TABLE bookings ADD COLUMN IF NOT EXISTS customer_confirmed_at timestamp with time zone;
                ALTER TABLE bookings ADD COLUMN IF NOT EXISTS customer_confirmation_note varchar(500);

                ALTER TABLE bookings ADD COLUMN IF NOT EXISTS policy_accepted_at timestamp with time zone;
                ALTER TABLE bookings ADD COLUMN IF NOT EXISTS late_fee_per_day decimal(10,2) DEFAULT 500.00;
                ALTER TABLE bookings ADD COLUMN IF NOT EXISTS inventory_code varchar(50);
                ALTER TABLE bookings ADD COLUMN IF NOT EXISTS pre_dispatch_condition varchar(250);
                ALTER TABLE bookings ADD COLUMN IF NOT EXISTS tamper_seal_code varchar(80);
                ALTER TABLE bookings ADD COLUMN IF NOT EXISTS packing_checklist_json text;
                ALTER TABLE bookings ADD COLUMN IF NOT EXISTS pre_pack_photos_json text;
                ALTER TABLE bookings ADD COLUMN IF NOT EXISTS backup_courier_name varchar(150);
                ALTER TABLE bookings ADD COLUMN IF NOT EXISTS backup_courier_phone varchar(30);
                ALTER TABLE bookings ADD COLUMN IF NOT EXISTS pickup_instructions varchar(500);
                ALTER TABLE bookings ADD COLUMN IF NOT EXISTS return_reminder_sent_at timestamp with time zone;
                ALTER TABLE bookings ADD COLUMN IF NOT EXISTS return_received_at timestamp with time zone;
                ALTER TABLE bookings ADD COLUMN IF NOT EXISTS customer_issue_reported_at timestamp with time zone;
                ALTER TABLE bookings ADD COLUMN IF NOT EXISTS customer_issue_type varchar(50);
                ALTER TABLE bookings ADD COLUMN IF NOT EXISTS customer_issue_details varchar(500);
                ALTER TABLE bookings ADD COLUMN IF NOT EXISTS customer_issue_photo_url varchar(500);
                ALTER TABLE bookings ADD COLUMN IF NOT EXISTS return_condition_grade varchar(50);
                ALTER TABLE bookings ADD COLUMN IF NOT EXISTS return_condition_notes varchar(500);
                ALTER TABLE bookings ADD COLUMN IF NOT EXISTS return_condition_photo_url varchar(500);
                ALTER TABLE bookings ADD COLUMN IF NOT EXISTS deposit_refund_status varchar(50);
                ALTER TABLE bookings ADD COLUMN IF NOT EXISTS return_inspected_at timestamp with time zone;
            ");
        }
        catch (Exception ex)
        {
            logger.LogWarning("Schema patch note: {Message}", ex.Message);
        }

        // Ensure default Platform Admin user exists
        if (!dbContext.Users.Any(u => u.Role == UserRole.Admin))
        {
            var adminUser = new User
            {
                Name = "Gourav Kumar",
                Email = "admin@lehengaverse.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("SecurePassword@123"),
                Role = UserRole.Admin,
                City = "Delhi",
                IsVerified = true,
                KycStatus = KycStatus.Verified,
                IsEmailVerified = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            dbContext.Users.Add(adminUser);
            dbContext.SaveChanges();
            logger.LogInformation("👑 Default Admin seeded successfully: admin@lehengaverse.com");
        }

        // Ensure default Delivery Partner user exists for Logistics & Dispatch testing
        if (!dbContext.Users.Any(u => u.Role == UserRole.DeliveryAgent))
        {
            var deliveryUser = new User
            {
                Name = "Vikram Rider (Delivery Partner)",
                Email = "delivery@lehengaverse.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Delivery@123"),
                Phone = "9899887766",
                Role = UserRole.DeliveryAgent,
                City = "Delhi",
                IsVerified = true,
                KycStatus = KycStatus.Verified,
                IsEmailVerified = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            dbContext.Users.Add(deliveryUser);
            dbContext.SaveChanges();
            logger.LogInformation("🚚 Default Delivery Agent seeded: delivery@lehengaverse.com");
        }

        // Ensure default Master Tailor user exists
        if (!dbContext.Users.Any(u => u.Role == UserRole.Tailor))
        {
            var tailorUser = new User
            {
                Name = "Master Ramesh (Tailor)",
                Email = "tailor@lehengaverse.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Tailor@123"),
                Phone = "9810987654",
                Role = UserRole.Tailor,
                City = "Delhi",
                IsVerified = true,
                KycStatus = KycStatus.Verified,
                IsEmailVerified = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            dbContext.Users.Add(tailorUser);
            dbContext.SaveChanges();
            logger.LogInformation("✂️ Default Tailor seeded: tailor@lehengaverse.com");
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred while migrating/seeding the database.");
    }
}

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Rent Lehenga API V1");
    c.RoutePrefix = "swagger";
});

app.UseCors("AllowAll");

// Authentication must come before Authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/", () => Results.Ok(new 
{ 
    status = "Healthy", 
    message = "Rent Lehenga API is running successfully!", 
    database = "PostgreSQL Connected",
    jwtAuth = "Enabled",
    version = "1.0.3-fast-async-email",
    timestamp = DateTime.UtcNow 
}));

app.MapGet("/diag", async (AppDbContext db) =>
{
    try
    {
        var canConnect = await db.Database.CanConnectAsync();
        var userCount = await db.Users.CountAsync();
        var admin = await db.Users.FirstOrDefaultAsync(u => u.Role == UserRole.Admin);
        return Results.Ok(new 
        { 
            canConnect, 
            userCount, 
            adminExists = admin != null, 
            adminEmail = admin?.Email 
        });
    }
    catch (Exception ex)
    {
        return Results.Problem(detail: ex.ToString(), statusCode: 500);
    }
});

app.MapControllers();

app.Run();
