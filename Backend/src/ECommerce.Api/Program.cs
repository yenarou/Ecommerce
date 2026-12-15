using System.Text;
using System.Threading.RateLimiting;
using ECommerce.Api.GraphQL;
using ECommerce.Api.GraphQL.Mutations;
using ECommerce.Api.GraphQL.Subscriptions;
using ECommerce.Application.Events;
using ECommerce.Application.Factories;
using ECommerce.Application.Services;
using ECommerce.Application.Interfaces;
using ECommerce.Application.Interfaces.Factories;
using ECommerce.Application.UseCases.Admin.Inventory;
using ECommerce.Application.UseCases.Admin.Categories;
using ECommerce.Application.UseCases.Admin.Orders;
using ECommerce.Application.UseCases.Admin.Products;
using ECommerce.Application.UseCases.Auth;
using ECommerce.Application.UseCases.Catalog;
using ECommerce.Application.UseCases.Checkout;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Repositories;
using ECommerce.Domain.Services;
using ECommerce.Domain.ValueObjects;
using ECommerce.Infrastructure.Auth;
using ECommerce.Infrastructure.Billing;
using ECommerce.Infrastructure.Payments;
using ECommerce.Infrastructure.Persistence.MongoDB.Configuration;
using ECommerce.Infrastructure.Persistence.MongoDB.Repositories;
using ECommerce.Infrastructure.Persistence.MongoDB.Seed;
using ECommerce.Infrastructure.Persistence.PostgreSQL.Context;
using ECommerce.Infrastructure.Persistence.PostgreSQL.Repositories;
using ECommerce.Infrastructure.Persistence.PostgreSQL.Seed;
using ECommerce.Infrastructure.Storage;
using HotChocolate.Types;
using ECommerce.Domain.Events;
using ECommerce.Infrastructure.Events;
using ECommerce.Infrastructure.Events.Handlers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Driver;

using ECommerce.Infrastructure.Notifications;
using ECommerce.Domain.Entities;

using ExceptionHandlerMiddleware = ECommerce.Api.Middleware.ExceptionHandlerMiddleware;

var builder = WebApplication.CreateBuilder(args);

// Infrastructure - Persistence - PostgreSQL
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PostgreSQL")));

// Infrastructure - Persistence - MongoDB
MongoDbConfiguration.Configure();

builder.Services.AddSingleton<IMongoClient>(new MongoClient(
    builder.Configuration.GetConnectionString("MongoDB")));
builder.Services.AddScoped(sp =>
    sp.GetRequiredService<IMongoClient>().GetDatabase("ECommerce"));

builder.Services.AddScoped<MongoDbSeeder>();

// Repositories
builder.Services.AddScoped<ICartRepository, PostgreSqlCartRepository>();
builder.Services.AddScoped<ICategoryRepository, MongoDbCategoryRepository>();
builder.Services.AddScoped<IOrderRepository, PostgreSqlOrderRepository>();
builder.Services.AddScoped<IProductRepository, MongoDbProductRepository>();
builder.Services.AddScoped<IUserRepository, PostgreSqlUserRepository>();
//backoffice
builder.Services.AddScoped<IStockMovementRepository, PostgreSqlStockMovementRepository>();

// Services
builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient<IGoogleAuthService, GoogleAuthService>();
builder.Services.AddHttpClient<IPaymentGateway, MercadoPagoGateway>();
builder.Services.Configure<CfdiOptions>(builder.Configuration.GetSection("Cfdi"));
var cfdiProvider = builder.Configuration["Cfdi:Provider"] ?? "Simulation";
if (cfdiProvider.Equals("Simulation", StringComparison.OrdinalIgnoreCase))
{
    builder.Services.AddScoped<ICfdiAdapter, SimulatedCfdiAdapter>();
}
else if (cfdiProvider.Equals("Http", StringComparison.OrdinalIgnoreCase))
{
    builder.Services.AddHttpClient<ICfdiAdapter, HttpCfdiAdapter>();
}
else
{
    throw new InvalidOperationException("Cfdi:Provider must be 'Simulation' or 'Http'.");
}
builder.Services.AddScoped<ITokenService, JwtTokenService>();
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();
builder.Services.AddScoped<ICartFactory, CartFactory>();
builder.Services.AddScoped<IImageStorage, LocalImageStorage>();
//backoffice
builder.Services.AddScoped<InventoryService>();

// Events
builder.Services.AddScoped<
    IDomainEventDispatcher,
    DomainEventDispatcher
>();
builder.Services.AddScoped<
    IDomainEventHandler<StockChangedDomainEvent>,
    StockChangedDomainEventHandler>();


// Use Cases - Auth
builder.Services.AddScoped<AuthenticateWithGoogleUseCase>();
builder.Services.AddScoped<LoginWithEmailUseCase>();
builder.Services.AddScoped<RegisterWithEmailUseCase>();
builder.Services.AddScoped<VerifyEmailUseCase>();
builder.Services.AddScoped<ResendVerificationEmailUseCase>();

// Use Cases - Catalog
builder.Services.AddScoped<GetCategoriesUseCase>();
builder.Services.AddScoped<GetCategoryUseCase>();
builder.Services.AddScoped<GetProductDetailsUseCase>();
builder.Services.AddScoped<GetPublishedProductsCase>();

// Use Cases - Checkout
builder.Services.AddScoped<CreateOrderUseCase>();
builder.Services.AddScoped<UpdateCartUseCase>();
builder.Services.AddScoped<GetActiveCartUseCase>();
builder.Services.AddScoped<ConfirmOrderPaymentUseCase>();
builder.Services.AddScoped<PayOrderUseCase>();
builder.Services.AddScoped<RequestCfdiUseCase>();
builder.Services.AddScoped<GetUserOrderHistoryUseCase>();

// Use Cases - Admin Products
builder.Services.AddScoped<LoginAdminUseCase>();
builder.Services.AddScoped<GetAdminProductsUseCase>();
builder.Services.AddScoped<CreateProductUseCase>();
builder.Services.AddScoped<UpdateProductUseCase>();
builder.Services.AddScoped<UpdateProductPriceUseCase>();
builder.Services.AddScoped<UpdateProductStockUseCase>();
builder.Services.AddScoped<UpdateProductImageUseCase>();
builder.Services.AddScoped<DeleteProductUseCase>();
builder.Services.AddScoped<SetProductPublicationUseCase>();
//backoffice
builder.Services.AddScoped<GetStockMovementsUseCase>();
builder.Services.AddScoped<AdjustProductStockUseCase>();

// Use Cases - AdminOrder
builder.Services.AddScoped<GetAdminOrdersUseCase>();
builder.Services.AddScoped<GetAdminOrderUseCase>();
builder.Services.AddScoped<UpdateOrderStatusUseCase>();

// PostgreSQL Seed - Admin Seeder
builder.Services.AddScoped<AdminUserSeeder>();

// Use Cases - Categories
builder.Services.AddScoped<CreateCategoryUseCase>();
builder.Services.AddScoped<UpdateCategoryUseCase>();
builder.Services.AddScoped<DeleteCategoryUseCase>();


builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor();
builder.Services.Configure<GoogleOptions>(builder.Configuration.GetSection("Google"));
builder.Services.Configure<MercadoPagoOptions>(builder.Configuration.GetSection("MercadoPago"));

builder.Services.Configure<PayPalOptions>(builder.Configuration.GetSection("PayPal"));
builder.Services.AddHttpClient<IPayPalGateway, PayPalGateway>();
builder.Services.AddScoped<CreatePayPalOrderUseCase>();
builder.Services.AddScoped<CapturePayPalOrderUseCase>();
builder.Services.Configure<SendGridOptions>(options =>
{
    builder.Configuration.GetSection("SendGrid").Bind(options);

    // El enlace de verificación debe apuntar al frontend del entorno actual.
    // Prioridad: SendGrid__FrontendBaseUrl / FRONTEND_BASE_URL, luego SITE_URL
    // y, por último, el primer origen permitido por CORS.
    var configuredFrontend = builder.Configuration["SendGrid:FrontendBaseUrl"]
        ?? builder.Configuration["FRONTEND_BASE_URL"];

    if (!string.IsNullOrWhiteSpace(configuredFrontend))
    {
        options.FrontendBaseUrl = configuredFrontend;
    }
    else
    {
        var corsOrigin = builder.Configuration["Cors:AllowedOrigins"]?
            .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .FirstOrDefault();

        options.FrontendBaseUrl = builder.Configuration["SITE_URL"]
            ?? (!string.IsNullOrWhiteSpace(corsOrigin) ? corsOrigin : options.FrontendBaseUrl);
    }
});
builder.Services.AddHttpClient<IOrderEmailSender, SendGridOrderEmailSender>(c => c.Timeout = TimeSpan.FromSeconds(10));
builder.Services.AddHttpClient<IAccountEmailSender, SendGridAccountEmailSender>(c => c.Timeout = TimeSpan.FromSeconds(10));

// Autenticación: el backend valida el token (JWT) en las rutas con [Authorize]
var configuredJwt = builder.Configuration.GetSection("Jwt").Get<JwtOptions>() ?? new JwtOptions();
var jwt = new JwtOptions
{
    SecretKey = !string.IsNullOrWhiteSpace(configuredJwt.SecretKey)
        ? configuredJwt.SecretKey
        : "desarrollo-local-clave-jwt-minimo-32-caracteres-2026",
    Issuer = !string.IsNullOrWhiteSpace(configuredJwt.Issuer) ? configuredJwt.Issuer : "Tareino",
    Audience = !string.IsNullOrWhiteSpace(configuredJwt.Audience) ? configuredJwt.Audience : "Tareino",
    ExpirationDays = configuredJwt.ExpirationDays > 0 ? configuredJwt.ExpirationDays : 7
};
builder.Services.Configure<JwtOptions>(options =>
{
    options.SecretKey = jwt.SecretKey;
    options.Issuer = jwt.Issuer;
    options.Audience = jwt.Audience;
    options.ExpirationDays = jwt.ExpirationDays;
});

var corsOrigins = builder.Configuration["Cors:AllowedOrigins"]?
    .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
    ?? [];

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy
            .WithOrigins(corsOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SecretKey)),
            ValidateLifetime = true,
            //roles
            RoleClaimType = "role"
        };
    });
builder.Services.AddAuthorization();

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("auth", httpContext =>
    {
        var clientKey = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return RateLimitPartition.GetFixedWindowLimiter(
            clientKey,
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            });
    });
});

builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>()
    .AddMutationType<Mutation>()
    .AddType<CheckoutMutation>()
    .AddType<AdminMutation>()
    .AddType<UploadType>()
    .AddSubscriptionType<ProductSubscriptions>()
    .AddInMemorySubscriptions()
    .ModifyRequestOptions(options =>
    
    {
        options.IncludeExceptionDetails = true;
    });
    
builder.Services
    .AddMcpServer()
    .WithHttpTransport()
    .WithToolsFromAssembly();

var app = builder.Build();

// Errores con código y mensaje claros (en lugar de un 500 genérico)
app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
{
    var error = context.Features.Get<IExceptionHandlerFeature>()?.Error;
    var (status, message) = error switch
    {
        EmailAlreadyRegisteredException => (409, "Ese correo ya está registrado."),
        InvalidCredentialsException or UserNotFoundException => (401, "Correo o contraseña incorrectos."),
        EmailNotVerifiedException => (403, "Debes verificar tu correo antes de iniciar sesión. Revisa tu bandeja de entrada."),
        InvalidEmailVerificationTokenException => (400, "El enlace de verificación no es válido o ya expiró. Solicita uno nuevo."),
        InvalidEmailException => (400, "El correo no es válido."),
        ArgumentException => (400, "Los datos enviados no son válidos."),
        _ => (500, "Error interno del servidor.")
    };

    context.Response.StatusCode = status;
    await context.Response.WriteAsJsonAsync(new { message });
}));

using (var scope = app.Services.CreateScope())
{
    try
    {
        var database = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>()
            .Database;
        database.EnsureCreated();
        await database.ExecuteSqlRawAsync("""
            ALTER TABLE "CartItem"
                ADD COLUMN IF NOT EXISTS "ProductId" uuid;
            ALTER TABLE "OrderItem"
                ADD COLUMN IF NOT EXISTS "ProductId" uuid;
            ALTER TABLE "Customization"
                ADD COLUMN IF NOT EXISTS "IsWrap" boolean NOT NULL DEFAULT FALSE;
            ALTER TABLE "Customization"
                ALTER COLUMN "Description" DROP NOT NULL;
            ALTER TABLE "users"
                ADD COLUMN IF NOT EXISTS "Role" integer NOT NULL DEFAULT 0;
            ALTER TABLE "users"
                ADD COLUMN IF NOT EXISTS "EmailVerified" boolean NOT NULL DEFAULT TRUE;
            ALTER TABLE "users"
                ALTER COLUMN "EmailVerified" SET DEFAULT FALSE;
            ALTER TABLE "users"
                ADD COLUMN IF NOT EXISTS "EmailVerificationTokenHash" text;
            ALTER TABLE "users"
                ADD COLUMN IF NOT EXISTS "EmailVerificationTokenExpiresAt" timestamp with time zone;
            ALTER TABLE "users"
                ADD COLUMN IF NOT EXISTS "ReceiveEmails" boolean NOT NULL DEFAULT FALSE;
            CREATE INDEX IF NOT EXISTS "IX_users_EmailVerificationTokenHash"
                ON "users" ("EmailVerificationTokenHash");
            """);
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "No se pudieron crear las tablas");
    }
}

using (var scope = app.Services.CreateScope())
{
    try
    {
        var seeder = scope.ServiceProvider
            .GetRequiredService<MongoDbSeeder>();

        await seeder.SeedAsync();
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "No se pudieron insertar los datos iniciales de MongoDB");
    }
}

// crear administrador de prueba development
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();

    var services = scope.ServiceProvider;
    var configuration = services.GetRequiredService<IConfiguration>();
    var db = services.GetRequiredService<ApplicationDbContext>();
    var passwordHasher = services.GetRequiredService<IPasswordHasher>();

    var name = configuration["AdminUser:Name"];
    var emailAddress = configuration["AdminUser:Email"];
    var password = configuration["AdminUser:Password"];

    if (!string.IsNullOrWhiteSpace(name) &&
        !string.IsNullOrWhiteSpace(emailAddress) &&
        !string.IsNullOrWhiteSpace(password))
    {
        var email = Email.Create(emailAddress);

        var existingUser = await db.Users
            .FirstOrDefaultAsync(u => u.Email == email);

        if (existingUser is null)
        {
            var admin = User.CreateLocalUser(
                name,
                email,
                passwordHasher.Hash(password),
                UserRole.Admin
            );
            admin.MarkEmailVerified();

            db.Users.Add(admin);
            await db.SaveChangesAsync();

            Console.WriteLine("Administrador de prueba creado.");
        }
        else
        {
            Console.WriteLine(
                "La cuenta ya existe. No se modificó su rol ni su contraseña.");
        }
    }
}

app.UseHttpsRedirection();

app.UseCors("Frontend");

app.UseRateLimiter();

app.UseMiddleware<ExceptionHandlerMiddleware>();

app.UseStaticFiles();


app.UseAuthentication();
app.UseAuthorization();

app.UseWebSockets();

app.MapControllers();

app.MapGraphQL();
app.MapGraphQLSchema("/graphql/schema");

app.MapMcp("/mcp");

app.Run();