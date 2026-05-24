using Microsoft.EntityFrameworkCore;
using Vetfeed.Data;
using Vetfeed.Helpers;
using Vetfeed.Repositories;
using Vetfeed.Repositories.IRepositories;
using Vetfeed.Services;
using Vetfeed.Services.IServices;
using Vetfeed.StoreContext;
using System.Text.Json.Serialization;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Vetfeed.Enums;
using Vetfeed.Models;
using Npgsql;
using Npgsql.NameTranslation;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Paste the JWT token only. Swagger will add the Bearer prefix."
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecuritySchemeReference("Bearer", document, null),
            new List<string>()
        }
    });
});

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]
                    ?? throw new InvalidOperationException("Jwt:Key is not configured.")))
        };

        options.Events = new JwtBearerEvents
        {
            OnChallenge = async context =>
            {
                if (!builder.Environment.IsDevelopment())
                    return;

                context.HandleResponse();
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json";

                var response = ApiResponse.FailureResult(
                    string.IsNullOrWhiteSpace(context.ErrorDescription)
                        ? "Unauthorized."
                        : context.ErrorDescription);

                await context.Response.WriteAsync(JsonSerializer.Serialize(response));
            }
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

// Infrastructure
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IStoreProvider, StoreProvider>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

// Database
// Npgsql requires enum types to be registered at the data source level for
// runtime query translation. HasPostgresEnum() in OnModelCreating only handles migrations.
// Sử dụng UpperCaseEnumTranslator để giữ nguyên tên enum khi map sang PostgreSQL
var translator = new NpgsqlNullNameTranslator();
var dataSourceBuilder = new NpgsqlDataSourceBuilder(builder.Configuration.GetConnectionString("DefaultConnection"));
dataSourceBuilder.MapEnum<AccountStatusEnum>("account_status_enum", translator);
dataSourceBuilder.MapEnum<CustomerStatusEnum>("customer_status_enum", translator);
dataSourceBuilder.MapEnum<CustomerTypeEnum>("customer_type_enum", translator);
dataSourceBuilder.MapEnum<EntityTypeEnum>("entity_type_enum", translator);
dataSourceBuilder.MapEnum<ImportReceiptStatusEnum>("import_receipt_status_enum", translator);
dataSourceBuilder.MapEnum<PaymentMethodEnum>("payment_method_enum", translator);
dataSourceBuilder.MapEnum<PaymentStatusEnum>("payment_status_enum", translator);
dataSourceBuilder.MapEnum<ProductStatusEnum>("product_status_enum", translator);
dataSourceBuilder.MapEnum<ProductTypeEnum>("product_type_enum", translator);
dataSourceBuilder.MapEnum<RefundMethodEnum>("refund_method_enum", translator);
dataSourceBuilder.MapEnum<RoleEnum>("role_enum", translator);
dataSourceBuilder.MapEnum<StoreStatusEnum>("store_status_enum", translator);
dataSourceBuilder.MapEnum<SupplierProductStatusEnum>("supplier_product_status_enum", translator);
dataSourceBuilder.MapEnum<SupplierStatusEnum>("supplier_status_enum", translator);
dataSourceBuilder.MapEnum<WarehouseStatusEnum>("warehouse_status_enum", translator);
dataSourceBuilder.MapEnum<WarehouseTransferStatusEnum>("warehouse_transfer_status_enum", translator);
dataSourceBuilder.MapEnum<StockMovementTypeEnum>("stock_movement_type_enum", translator);
var dataSource = dataSourceBuilder.Build();

builder.Services.AddDbContext<VetFeedDbContext>(options =>
    options.UseNpgsql(dataSource));

// Repositories & Unit of Work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IPriceRepository, PriceRepository>();
builder.Services.AddScoped<IUnitConversionRepository, UnitConversionRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IWarehouseRepository, WarehouseRepository>();
builder.Services.AddScoped<ISupplierProductRepository, SupplierProductRepository>();
builder.Services.AddScoped<IBatchRepository, BatchRepository>();
builder.Services.AddScoped<IInventoryRepository, InventoryRepository>();
builder.Services.AddScoped<IStockMovementRepository, StockMovementRepository>();
builder.Services.AddScoped<IImportReceiptRepository, ImportReceiptRepository>();
builder.Services.AddScoped<IImportReceiptItemRepository, ImportReceiptItemRepository>();
builder.Services.AddScoped<IWarehouseTransferRepository, WarehouseTransferRepository>();
builder.Services.AddScoped<IWarehouseTransferItemRepository, WarehouseTransferItemRepository>();
builder.Services.AddScoped<IReturnReceiptRepository, ReturnReceiptRepository>();
builder.Services.AddScoped<IReturnReceiptItemRepository, ReturnReceiptItemRepository>();
builder.Services.AddScoped<ISalesInvoiceRepository, SalesInvoiceRepository>();
builder.Services.AddScoped<ISalesInvoiceItemRepository, SalesInvoiceItemRepository>();
builder.Services.AddScoped<IDebtRepository, DebtRepository>();

// Services
builder.Services.AddScoped<ISupplierService, SupplierService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IWarehouseService, WarehouseService>();
builder.Services.AddScoped<IInventoryService, InventoryService>();
builder.Services.AddScoped<IImportService, ImportService>();
builder.Services.AddScoped<ITransferService, TransferService>();
builder.Services.AddScoped<IReturnService, ReturnService>();
builder.Services.AddScoped<ISalesInvoiceService, SalesInvoiceService>();
builder.Services.AddScoped<IDebtService, DebtService>();
builder.Services.AddScoped<IAuthService, AuthService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
