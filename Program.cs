using Microsoft.EntityFrameworkCore;
using Vetfeed.Data;
using Vetfeed.Helpers;
using Vetfeed.Repositories;
using Vetfeed.Repositories.IRepositories;
using Vetfeed.Services;
using Vetfeed.Services.IServices;
using Vetfeed.StoreContext;
using System.Text.Json.Serialization;
using System.Security.Claims;
using Vetfeed.Enums;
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
builder.Services.AddSwaggerGen();

// Infrastructure
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IStoreProvider, StoreProvider>();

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
dataSourceBuilder.MapEnum<WarehouseTransferItemStatusEnum>("warehouse_transfer_item_status_enum", translator);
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



var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.Use(async (context, next) =>
{
    var claims = new List<Claim>
    {
        new Claim("storeId", "11111111-1111-1111-1111-111111111111"),
        new Claim(ClaimTypes.Role, "ADMIN") // or "USER"
    };

    var identity = new ClaimsIdentity(claims, "TestAuth");
    context.User = new ClaimsPrincipal(identity);

    await next();
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
