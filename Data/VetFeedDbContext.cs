using Microsoft.EntityFrameworkCore;
using Vetfeed.Models;
using Vetfeed.StoreContext;
using Vetfeed.Enums;
namespace Vetfeed.Data;

/// <summary>
/// Clean, hand-written DbContext for VetFeed multi-store architecture.
///
/// Assumptions:
/// - Your entity classes already exist in the Models folder.
/// - Your PostgreSQL table/column names are snake_case.
/// - If you are not using a snake_case naming convention package, add [Column] attributes
///   or explicit HasColumnName() mappings in your entities/configurations.
/// - Enum mapping can be added later with HasPostgresEnum<...>() once enum files are finalized.
/// </summary>
public class VetFeedDbContext : DbContext
{
    private readonly IStoreProvider _storeProvider;

    public VetFeedDbContext(
        DbContextOptions<VetFeedDbContext> options,
        IStoreProvider storeProvider)
        : base(options)
    {
        _storeProvider = storeProvider;
    }

    public DbSet<Store> Stores => Set<Store>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<UnitConversion> UnitConversions => Set<UnitConversion>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<SupplierProduct> SupplierProducts => Set<SupplierProduct>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<Batch> Batches => Set<Batch>();
    public DbSet<Inventory> Inventories => Set<Inventory>();
    public DbSet<Price> Prices => Set<Price>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Debt> Debts => Set<Debt>();
    public DbSet<ImportReceipt> ImportReceipts => Set<ImportReceipt>();
    public DbSet<ImportReceiptItem> ImportReceiptItems => Set<ImportReceiptItem>();
    public DbSet<SalesInvoice> SalesInvoices => Set<SalesInvoice>();
    public DbSet<SalesInvoiceItem> SalesInvoiceItems => Set<SalesInvoiceItem>();
    public DbSet<ReturnReceipt> ReturnReceipts => Set<ReturnReceipt>();
    public DbSet<ReturnReceiptItem> ReturnReceiptItems => Set<ReturnReceiptItem>();
    public DbSet<WarehouseTransfer> WarehouseTransfers => Set<WarehouseTransfer>();
    public DbSet<WarehouseTransferItem> WarehouseTransferItems => Set<WarehouseTransferItem>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // PostgreSQL enum mappings
        modelBuilder.HasPostgresEnum<AccountStatusEnum>("account_status_enum");
        modelBuilder.HasPostgresEnum<CustomerStatusEnum>("customer_status_enum");
        modelBuilder.HasPostgresEnum<CustomerTypeEnum>("customer_type_enum");
        modelBuilder.HasPostgresEnum<EntityTypeEnum>("entity_type_enum");
        modelBuilder.HasPostgresEnum<ImportReceiptStatusEnum>("import_receipt_status_enum");
        modelBuilder.HasPostgresEnum<PaymentMethodEnum>("payment_method_enum");
        modelBuilder.HasPostgresEnum<PaymentStatusEnum>("payment_status_enum");
        modelBuilder.HasPostgresEnum<ProductStatusEnum>("product_status_enum");
        modelBuilder.HasPostgresEnum<ProductTypeEnum>("product_type_enum");
        modelBuilder.HasPostgresEnum<RefundMethodEnum>("refund_method_enum");
        modelBuilder.HasPostgresEnum<RoleEnum>("role_enum");
        modelBuilder.HasPostgresEnum<StoreStatusEnum>("store_status_enum");
        modelBuilder.HasPostgresEnum<SupplierProductStatusEnum>("supplier_product_status_enum");
        modelBuilder.HasPostgresEnum<SupplierStatusEnum>("supplier_status_enum");
        modelBuilder.HasPostgresEnum<WarehouseStatusEnum>("warehouse_status_enum");
        modelBuilder.HasPostgresEnum<WarehouseTransferStatusEnum>("warehouse_transfer_status_enum");
        modelBuilder.HasPostgresEnum<StockMovementTypeEnum>("stock_movement_type_enum");


        ConfigureStore(modelBuilder);
        ConfigureUser(modelBuilder);
        ConfigureProduct(modelBuilder);
        ConfigureUnitConversion(modelBuilder);
        ConfigureSupplier(modelBuilder);
        ConfigureSupplierProduct(modelBuilder);
        ConfigureWarehouse(modelBuilder);
        ConfigureBatch(modelBuilder);
        ConfigureInventory(modelBuilder);
        ConfigurePrice(modelBuilder);
        ConfigureCustomer(modelBuilder);
        ConfigureDebt(modelBuilder);
        ConfigureImportReceipt(modelBuilder);
        ConfigureImportReceiptItem(modelBuilder);
        ConfigureSalesInvoice(modelBuilder);
        ConfigureSalesInvoiceItem(modelBuilder);
        ConfigureReturnReceipt(modelBuilder);
        ConfigureReturnReceiptItem(modelBuilder);
        ConfigureWarehouseTransfer(modelBuilder);
        ConfigureWarehouseTransferItem(modelBuilder);
        ConfigureStockMovement(modelBuilder);


        // Global tenant filters.
        // NOTE:
        // - Tables that have StoreId are filtered here.
        // - Child tables without StoreId (batches, inventories, receipt items, invoice items, etc.)
        //   are indirectly scoped through their parent tables.
        // - For system-admin views, use IgnoreQueryFilters() when needed.
        modelBuilder.Entity<User>().HasQueryFilter(x => x.StoreId == _storeProvider.StoreId || _storeProvider.IsSystemAdmin);
        modelBuilder.Entity<Product>().HasQueryFilter(x => x.StoreId == _storeProvider.StoreId || _storeProvider.IsSystemAdmin);
        modelBuilder.Entity<Supplier>().HasQueryFilter(x => x.StoreId == _storeProvider.StoreId || _storeProvider.IsSystemAdmin);
        modelBuilder.Entity<Warehouse>().HasQueryFilter(x => x.StoreId == _storeProvider.StoreId || _storeProvider.IsSystemAdmin);
        modelBuilder.Entity<Customer>().HasQueryFilter(x => x.StoreId == _storeProvider.StoreId || _storeProvider.IsSystemAdmin);
        modelBuilder.Entity<Debt>().HasQueryFilter(x => x.StoreId == _storeProvider.StoreId || _storeProvider.IsSystemAdmin);
        modelBuilder.Entity<ImportReceipt>().HasQueryFilter(x => x.StoreId == _storeProvider.StoreId || _storeProvider.IsSystemAdmin);
        modelBuilder.Entity<SalesInvoice>().HasQueryFilter(x => x.StoreId == _storeProvider.StoreId || _storeProvider.IsSystemAdmin);
        modelBuilder.Entity<ReturnReceipt>().HasQueryFilter(x => x.StoreId == _storeProvider.StoreId || _storeProvider.IsSystemAdmin);
        modelBuilder.Entity<WarehouseTransfer>().HasQueryFilter(x => x.StoreId == _storeProvider.StoreId || _storeProvider.IsSystemAdmin);
        modelBuilder.Entity<StockMovement>().HasQueryFilter(x => x.StoreId == _storeProvider.StoreId || _storeProvider.IsSystemAdmin);
        modelBuilder.Entity<Batch>().HasQueryFilter(x => x.Product != null && (x.Product.StoreId == _storeProvider.StoreId || _storeProvider.IsSystemAdmin));
        // Match child entities (no StoreId) to their parent filters to avoid filtered-out required principals.
        modelBuilder.Entity<ImportReceiptItem>().HasQueryFilter(x => x.ImportReceipt != null && (x.ImportReceipt.StoreId == _storeProvider.StoreId || _storeProvider.IsSystemAdmin));
        modelBuilder.Entity<Inventory>().HasQueryFilter(x => x.Warehouse != null && (x.Warehouse.StoreId == _storeProvider.StoreId || _storeProvider.IsSystemAdmin));
        modelBuilder.Entity<Price>().HasQueryFilter(x => x.Product != null && (x.Product.StoreId == _storeProvider.StoreId || _storeProvider.IsSystemAdmin));
        modelBuilder.Entity<ReturnReceiptItem>().HasQueryFilter(x => x.ReturnReceipt != null && (x.ReturnReceipt.StoreId == _storeProvider.StoreId || _storeProvider.IsSystemAdmin));
        modelBuilder.Entity<UnitConversion>().HasQueryFilter(x => x.Product != null && (x.Product.StoreId == _storeProvider.StoreId || _storeProvider.IsSystemAdmin));
        modelBuilder.Entity<WarehouseTransferItem>().HasQueryFilter(x => x.WarehouseTransfer != null && (x.WarehouseTransfer.StoreId == _storeProvider.StoreId || _storeProvider.IsSystemAdmin));
        modelBuilder.Entity<SalesInvoiceItem>().HasQueryFilter(x => x.SalesInvoice != null && (x.SalesInvoice.StoreId == _storeProvider.StoreId || _storeProvider.IsSystemAdmin));
        modelBuilder.Entity<SupplierProduct>().HasQueryFilter(x => x.Supplier != null && (x.Supplier.StoreId == _storeProvider.StoreId || _storeProvider.IsSystemAdmin));
    }

    private static void ConfigureStore(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Store>(entity =>
        {
            entity.ToTable("stores");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .HasDefaultValueSql("gen_random_uuid()");

            entity.Property(x => x.StoreCode)
                .HasColumnName("store_code")
                .IsRequired();

            entity.HasIndex(x => x.StoreCode).IsUnique();

            entity.Property(x => x.StoreName)
                .HasColumnName("store_name")
                .IsRequired();

            entity.Property(x => x.Address)
                .HasColumnName("address");

            entity.Property(x => x.PhoneNumber)
                .HasColumnName("phone_number");

            entity.Property(x => x.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");



            entity.Property(x => x.Status)
                .HasColumnName("status")
                .HasColumnType("store_status_enum")
                .IsRequired();
        });
    }

    private static void ConfigureUser(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .HasDefaultValueSql("gen_random_uuid()");

            entity.Property(x => x.StoreId)
                .HasColumnName("store_id");

            entity.Property(x => x.Email)
                .HasColumnName("email")
                .IsRequired();

            entity.HasIndex(x => x.Email).IsUnique();
            entity.HasIndex(x => x.Role)
                .IsUnique()
                .HasFilter("role = 'ADMIN' AND status <> 'DELETED'");

            entity.Property(x => x.PasswordHash)
                .HasColumnName("password_hash")
                .IsRequired();

            entity.Property(x => x.FullName)
                .HasColumnName("full_name")
                .IsRequired();

            entity.Property(x => x.PhoneNumber)
                .HasColumnName("phone_number");

            entity.Property(x => x.AvatarUrl)
                .HasColumnName("avatar_url");

            entity.Property(x => x.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(x => x.Role)
                .HasColumnName("role")
                .HasColumnType("role_enum")
                .IsRequired();

            entity.Property(x => x.Status)
                .HasColumnName("status")
                .HasColumnType("account_status_enum")
                .IsRequired();

            entity.HasOne<Store>()
                .WithMany(s => s.Users)
                .HasForeignKey(x => x.StoreId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureProduct(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("products");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .HasDefaultValueSql("gen_random_uuid()");

            entity.Property(x => x.StoreId)
                .HasColumnName("store_id")
                .IsRequired();

            entity.Property(x => x.ProductCode)
                .HasColumnName("product_code")
                .IsRequired();

            entity.Property(x => x.ProductName)
                .HasColumnName("product_name")
                .IsRequired();

            entity.Property(x => x.BaseUnit)
                .HasColumnName("base_unit")
                .IsRequired();

            entity.Property(x => x.ProductImage)
                .HasColumnName("product_image");

            entity.Property(x => x.Notes)
                .HasColumnName("notes");

            entity.Property(x => x.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(x => x.ProductType)
                .HasColumnName("product_type")
                .HasColumnType("product_type_enum")
                .IsRequired();

            entity.Property(x => x.Status)
                .HasColumnName("status")
                .HasColumnType("product_status_enum")
                .IsRequired();

            entity.HasOne<Store>()
                .WithMany()
                .HasForeignKey(x => x.StoreId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureUnitConversion(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UnitConversion>(entity =>
        {
            entity.ToTable("unit_conversions");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .HasDefaultValueSql("gen_random_uuid()");

            entity.Property(x => x.ProductId)
                .HasColumnName("product_id")
                .IsRequired();

            entity.Property(x => x.ImportUnit)
                .HasColumnName("import_unit")
                .IsRequired();

            entity.Property(x => x.ConversionRate)
                .HasColumnName("conversion_rate")
                .HasPrecision(18, 2)
                .IsRequired();

            entity.HasOne(x => x.Product)
                .WithMany(p => p.UnitConversions)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigureSupplier(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.ToTable("suppliers");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .HasDefaultValueSql("gen_random_uuid()");

            entity.Property(x => x.StoreId)
                .HasColumnName("store_id")
                .IsRequired();

            entity.Property(x => x.SupplierCode)
                .HasColumnName("supplier_code")
                .IsRequired();

            entity.Property(x => x.SupplierName)
                .HasColumnName("supplier_name")
                .IsRequired();

            entity.Property(x => x.PhoneNumber)
                .HasColumnName("phone_number")
                .IsRequired();

            entity.Property(x => x.Address)
                .HasColumnName("address");

            entity.Property(x => x.Notes)
                .HasColumnName("notes");

            entity.Property(x => x.CurrentDebtAmount)
                .HasColumnName("current_debt_amount")
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(x => x.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(x => x.Status)
                .HasColumnName("status")
                .HasColumnType("supplier_status_enum")
                .IsRequired();

            entity.HasOne<Store>()
                .WithMany()
                .HasForeignKey(x => x.StoreId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureSupplierProduct(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SupplierProduct>(entity =>
        {
            entity.ToTable("supplier_products");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .HasDefaultValueSql("gen_random_uuid()");

            entity.Property(x => x.SupplierId)
                .HasColumnName("supplier_id")
                .IsRequired();

            entity.Property(x => x.ProductId)
                .HasColumnName("product_id")
                .IsRequired();

            entity.Property(x => x.DefaultImportPrice)
                .HasColumnName("default_import_price")
                .HasPrecision(18, 2);

            entity.Property(x => x.Notes)
                .HasColumnName("notes");

            entity.Property(x => x.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(x => x.Status)
                .HasColumnName("status")
                .HasColumnType("supplier_product_status_enum")
                .IsRequired();

            entity.HasOne(x => x.Supplier)
                .WithMany(s => s.SupplierProducts)
                .HasForeignKey(x => x.SupplierId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Product)
                .WithMany(p => p.SupplierProducts)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigureWarehouse(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Warehouse>(entity =>
        {
            entity.ToTable("warehouses");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .HasDefaultValueSql("gen_random_uuid()");

            entity.Property(x => x.StoreId)
                .HasColumnName("store_id")
                .IsRequired();

            entity.Property(x => x.WarehouseCode)
                .HasColumnName("warehouse_code")
                .IsRequired();

            entity.Property(x => x.WarehouseName)
                .HasColumnName("warehouse_name")
                .IsRequired();

            entity.Property(x => x.Address)
                .HasColumnName("address")
                .IsRequired();

            entity.Property(x => x.Notes)
                .HasColumnName("notes");

            entity.Property(x => x.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(x => x.Status)
                .HasColumnName("status")
                .HasColumnType("warehouse_status_enum")
                .IsRequired();

            entity.HasOne<Store>()
                .WithMany()
                .HasForeignKey(x => x.StoreId)
                .OnDelete(DeleteBehavior.Restrict);

            // relationships (keep inside same block)
            entity.HasMany(x => x.WarehouseTransferFroms)
                .WithOne(x => x.FromWarehouse)
                .HasForeignKey(x => x.FromWarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(x => x.WarehouseTransferTos)
                .WithOne(x => x.ToWarehouse)
                .HasForeignKey(x => x.ToWarehouseId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureBatch(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Batch>(entity =>
        {
            entity.ToTable("batches");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .HasDefaultValueSql("gen_random_uuid()");

            entity.Property(x => x.BatchCode)
                .HasColumnName("batch_code")
                .IsRequired();

            entity.Property(x => x.ProductId)
                .HasColumnName("product_id")
                .IsRequired();

            entity.Property(x => x.ManufactureDate)
                .HasColumnName("manufacture_date")
                .HasColumnType("date");

            entity.Property(x => x.ExpiryDate)
                .HasColumnName("expiry_date")
                .HasColumnType("date")
                .IsRequired();

            entity.HasOne(x => x.Product)
                .WithMany(p => p.Batches)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigureInventory(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Inventory>(entity =>
        {
            entity.ToTable("inventories");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .HasDefaultValueSql("gen_random_uuid()");

            entity.Property(x => x.WarehouseId)
                .HasColumnName("warehouse_id")
                .IsRequired();

            entity.Property(x => x.BatchId)
                .HasColumnName("batch_id")
                .IsRequired();



            entity.Property(x => x.BaseQuantity)
                .HasColumnName("base_quantity")
                .HasPrecision(18, 2)
                .HasDefaultValue(0m)
                .IsRequired();

            entity.Property(x => x.AverageCostPrice)
                .HasColumnName("average_cost_price")
                .HasPrecision(18, 2)
                .HasDefaultValue(0m)
                .IsRequired();

            entity.Property(x => x.UpdatedAt)
                .HasColumnName("updated_at")
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(x => x.Warehouse)
                .WithMany(w => w.Inventories)
                .HasForeignKey(x => x.WarehouseId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Batch)
                .WithMany(b => b.Inventories)
                .HasForeignKey(x => x.BatchId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigurePrice(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Price>(entity =>
        {
            entity.ToTable("prices");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .HasDefaultValueSql("gen_random_uuid()");

            entity.Property(x => x.ProductId)
                .HasColumnName("product_id")
                .IsRequired();

            entity.Property(x => x.SalePrice)
                .HasColumnName("sale_price")
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(x => x.EffectiveFrom)
                .HasColumnName("effective_from")
                .HasColumnType("timestamp with time zone")
                .IsRequired();

            entity.Property(x => x.EffectiveTo)
                .HasColumnName("effective_to")
                .HasColumnType("timestamp with time zone");

            entity.Property(x => x.Notes)
                .HasColumnName("notes");

            entity.Property(x => x.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(x => x.Product)
                .WithMany(p => p.Prices)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigureCustomer(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("customers");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .HasDefaultValueSql("gen_random_uuid()");

            entity.Property(x => x.StoreId)
                .HasColumnName("store_id")
                .IsRequired();

            entity.Property(x => x.CustomerCode)
                .HasColumnName("customer_code")
                .IsRequired();

            entity.Property(x => x.CustomerName)
                .HasColumnName("customer_name")
                .IsRequired();

            entity.Property(x => x.PhoneNumber)
                .HasColumnName("phone_number");

            entity.Property(x => x.Address)
                .HasColumnName("address");

            entity.Property(x => x.DebtLimit)
                .HasColumnName("debt_limit")
                .HasPrecision(18, 2);

            entity.Property(x => x.TotalPurchaseAmount)
                .HasColumnName("total_purchase_amount")
                .HasPrecision(18, 2)
                .HasDefaultValue(0m)
                .IsRequired();

            entity.Property(x => x.CurrentDebtAmount)
                .HasColumnName("current_debt_amount")
                .HasPrecision(18, 2)
                .HasDefaultValue(0m)
                .IsRequired();

            entity.Property(x => x.Notes)
                .HasColumnName("notes");

            entity.Property(x => x.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(x => x.CustomerType)
                .HasColumnName("customer_type")
                .HasColumnType("customer_type_enum")
                .IsRequired();

            entity.Property(x => x.Status)
                .HasColumnName("status")
                .HasColumnType("customer_status_enum")
                .IsRequired();

            entity.HasOne<Store>()
                .WithMany()
                .HasForeignKey(x => x.StoreId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureDebt(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Debt>(entity =>
        {
            entity.ToTable("debts");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .HasDefaultValueSql("gen_random_uuid()");

            entity.Property(x => x.StoreId)
                .HasColumnName("store_id")
                .IsRequired();

            entity.Property(x => x.EntityId)
                .HasColumnName("entity_id")
                .IsRequired();

            entity.Property(x => x.ReferenceId)
                .HasColumnName("reference_id");

            entity.Property(x => x.Amount)
                .HasColumnName("amount")
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(x => x.IncurredAt)
                .HasColumnName("incurred_at")
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(x => x.DueDate)
                .HasColumnName("due_date")
                .HasColumnType("date");

            entity.Property(x => x.Notes)
                .HasColumnName("notes");

            entity.Property(x => x.EntityType)
                .HasColumnName("entity_type")
                .HasColumnType("entity_type_enum")
                .IsRequired();

            entity.HasOne<Store>()
                .WithMany()
                .HasForeignKey(x => x.StoreId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureImportReceipt(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ImportReceipt>(entity =>
        {
            entity.ToTable("import_receipts");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .HasDefaultValueSql("gen_random_uuid()");

            entity.Property(x => x.StoreId)
                .HasColumnName("store_id")
                .IsRequired();

            entity.Property(x => x.ImportReceiptCode)
                .HasColumnName("import_receipt_code")
                .IsRequired();

            entity.Property(x => x.SupplierId)
                .HasColumnName("supplier_id")
                .IsRequired();

            entity.Property(x => x.WarehouseId)
                .HasColumnName("warehouse_id")
                .IsRequired();

            entity.Property(x => x.TotalAmount)
                .HasColumnName("total_amount")
                .HasPrecision(18, 2)
                .HasDefaultValue(0m)
                .IsRequired();

            entity.Property(x => x.PaidAmount)
                .HasColumnName("paid_amount")
                .HasPrecision(18, 2)
                .HasDefaultValue(0m)
                .IsRequired();

            entity.Property(x => x.DebtAmount)
                .HasColumnName("debt_amount")
                .HasPrecision(18, 2)
                .HasDefaultValue(0m)
                .IsRequired();

            entity.Property(x => x.PaymentMethod)
                .HasColumnName("payment_method")
                .HasColumnType("payment_method_enum")
                .IsRequired();

            entity.Property(x => x.Notes)
                .HasColumnName("notes");

            entity.Property(x => x.UpdatedAt)
                .HasColumnName("updated_at")
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(x => x.Status)
                .HasColumnName("status")
                .HasColumnType("import_receipt_status_enum")
                .IsRequired();

            entity.HasOne<Store>()
                .WithMany()
                .HasForeignKey(x => x.StoreId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Supplier)
                .WithMany(s => s.ImportReceipts)
                .HasForeignKey(x => x.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Warehouse)
                .WithMany(w => w.ImportReceipts)
                .HasForeignKey(x => x.WarehouseId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureImportReceiptItem(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ImportReceiptItem>(entity =>
        {
            entity.ToTable("import_receipt_items");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .HasDefaultValueSql("gen_random_uuid()");

            entity.Property(x => x.ImportReceiptId)
                .HasColumnName("import_receipt_id")
                .IsRequired();

            entity.Property(x => x.BatchId)
                .HasColumnName("batch_id")
                .IsRequired();

            entity.Property(x => x.Quantity)
                .HasColumnName("quantity")
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(x => x.UnitPrice)
                .HasColumnName("unit_price")
                .HasPrecision(18, 2);

            entity.Property(x => x.ImportUnit)
                .HasColumnName("import_unit")
                .IsRequired();

            entity.Property(x => x.ConvertedQuantity)
                .HasColumnName("converted_quantity")
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(x => x.BaseUnitPrice)
                .HasColumnName("base_unit_price")
                .HasPrecision(18, 2)
                .IsRequired();

            entity.HasOne(x => x.ImportReceipt)
                .WithMany(ir => ir.ImportReceiptItems)
                .HasForeignKey(x => x.ImportReceiptId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Batch)
                .WithMany(b => b.ImportReceiptItems)
                .HasForeignKey(x => x.BatchId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureSalesInvoice(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SalesInvoice>(entity =>
        {
            entity.ToTable("sales_invoices");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .HasDefaultValueSql("gen_random_uuid()");

            entity.Property(x => x.StoreId)
                .HasColumnName("store_id")
                .IsRequired();

            entity.Property(x => x.SalesInvoiceCode)
                .HasColumnName("sales_invoice_code")
                .IsRequired();

            entity.Property(x => x.CustomerId)
                .HasColumnName("customer_id")
                .IsRequired();

            entity.Property(x => x.SaleDate)
                .HasColumnName("sale_date")
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(x => x.SubtotalAmount)
                .HasColumnName("subtotal_amount")
                .HasPrecision(18, 2)
                .HasDefaultValue(0m)
                .IsRequired();

            entity.Property(x => x.DiscountPercent)
                .HasColumnName("discount_percent")
                .HasPrecision(5, 2)
                .HasDefaultValue(0m)
                .IsRequired();

            entity.Property(x => x.DiscountAmount)
                .HasColumnName("discount_amount")
                .HasPrecision(18, 2)
                .HasDefaultValue(0m)
                .IsRequired();

            entity.Property(x => x.FinalAmount)
                .HasColumnName("final_amount")
                .HasPrecision(18, 2)
                .HasDefaultValue(0m)
                .IsRequired();

            entity.Property(x => x.DepositAmount)
                .HasColumnName("deposit_amount")
                .HasPrecision(18, 2)
                .HasDefaultValue(0m)
                .IsRequired();

            entity.Property(x => x.DebtAmount)
                .HasColumnName("debt_amount")
                .HasPrecision(18, 2)
                .HasDefaultValue(0m)
                .IsRequired();

            entity.Property(x => x.DueDate)
                .HasColumnName("due_date")
                .HasColumnType("date");

            entity.Property(x => x.Notes)
                .HasColumnName("notes");

            entity.Property(x => x.PaymentMethod)
                .HasColumnName("payment_method")
                .HasColumnType("payment_method_enum")
                .IsRequired();

            entity.Property(x => x.PaymentStatus)
                .HasColumnName("payment_status")
                .HasColumnType("payment_status_enum")
                .IsRequired();

            entity.HasOne<Store>()
                .WithMany()
                .HasForeignKey(x => x.StoreId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Customer)
                .WithMany(c => c.SalesInvoices)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureSalesInvoiceItem(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SalesInvoiceItem>(entity =>
        {
            entity.ToTable("sales_invoice_items");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .HasDefaultValueSql("gen_random_uuid()");

            entity.Property(x => x.SalesInvoiceId)
                .HasColumnName("sales_invoice_id")
                .IsRequired();

            entity.Property(x => x.ProductId)
                .HasColumnName("product_id")
                .IsRequired();

            entity.Property(x => x.WarehouseId)
                .HasColumnName("warehouse_id")
                .IsRequired();

            entity.Property(x => x.BatchId)
                .HasColumnName("batch_id")
                .IsRequired();

            entity.Property(x => x.Quantity)
                .HasColumnName("quantity")
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(x => x.UnitPrice)
                .HasColumnName("unit_price")
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(x => x.SaleUnit)
                .HasColumnName("sale_unit")
                .IsRequired();

            entity.Property(x => x.ConvertedQuantity)
                .HasColumnName("converted_quantity")
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(x => x.BaseCostPrice)
                .HasColumnName("base_cost_price")
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(x => x.TotalCostAmount)
                .HasColumnName("total_cost_amount")
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(x => x.Notes)
                .HasColumnName("notes");

            entity.HasOne(x => x.SalesInvoice)
                .WithMany(si => si.SalesInvoiceItems)
                .HasForeignKey(x => x.SalesInvoiceId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Warehouse)
                .WithMany(w => w.SalesInvoiceItems)
                .HasForeignKey(x => x.WarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Batch)
                .WithMany(b => b.SalesInvoiceItems)
                .HasForeignKey(x => x.BatchId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureReturnReceipt(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ReturnReceipt>(entity =>
        {
            entity.ToTable("return_receipts");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .HasDefaultValueSql("gen_random_uuid()");

            entity.Property(x => x.StoreId)
                .HasColumnName("store_id")
                .IsRequired();

            entity.Property(x => x.ReturnReceiptCode)
                .HasColumnName("return_receipt_code")
                .IsRequired();

            entity.Property(x => x.ReturnDate)
                .HasColumnName("return_date")
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(x => x.SalesInvoiceId)
                .HasColumnName("sales_invoice_id")
                .IsRequired();

            entity.Property(x => x.CustomerId)
                .HasColumnName("customer_id")
                .IsRequired();

            entity.Property(x => x.Reason)
                .HasColumnName("reason");

            entity.Property(x => x.TotalAmount)
                .HasColumnName("total_amount")
                .HasPrecision(18, 2)
                .HasDefaultValue(0m)
                .IsRequired();

            entity.Property(x => x.RefundMethod)
                .HasColumnName("refund_method")
                .HasColumnType("refund_method_enum")
                .IsRequired();

            entity.HasOne<Store>()
                .WithMany()
                .HasForeignKey(x => x.StoreId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.SalesInvoice)
                .WithMany(si => si.ReturnReceipts)
                .HasForeignKey(x => x.SalesInvoiceId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Customer)
                .WithMany(c => c.ReturnReceipts)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureReturnReceiptItem(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ReturnReceiptItem>(entity =>
        {
            entity.ToTable("return_receipt_items");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .HasDefaultValueSql("gen_random_uuid()");

            entity.Property(x => x.ReturnReceiptId)
                .HasColumnName("return_receipt_id")
                .IsRequired();

            entity.Property(x => x.BatchId)
                .HasColumnName("batch_id")
                .IsRequired();

            entity.Property(x => x.ReturnQuantity)
                .HasColumnName("return_quantity")
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(x => x.RefundUnitPrice)
                .HasColumnName("refund_unit_price")
                .HasPrecision(18, 2)
                .HasDefaultValue(0m)
                .IsRequired();

            entity.Property(x => x.ReturnUnit)
                .HasColumnName("return_unit")
                .IsRequired();

            entity.Property(x => x.Notes)
                .HasColumnName("notes");

            entity.HasOne(x => x.ReturnReceipt)
                .WithMany(rr => rr.ReturnReceiptItems)
                .HasForeignKey(x => x.ReturnReceiptId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Batch)
                .WithMany(b => b.ReturnReceiptItems)
                .HasForeignKey(x => x.BatchId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureWarehouseTransfer(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<WarehouseTransfer>(entity =>
        {
            entity.ToTable("warehouse_transfers");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .HasDefaultValueSql("gen_random_uuid()");

            entity.Property(x => x.StoreId)
                .HasColumnName("store_id")
                .IsRequired();

            entity.Property(x => x.TransferCode)
                .HasColumnName("transfer_code")
                .IsRequired();

            entity.Property(x => x.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(x => x.FromWarehouseId)
                .HasColumnName("from_warehouse_id")
                .IsRequired();

            entity.Property(x => x.ToWarehouseId)
                .HasColumnName("to_warehouse_id")
                .IsRequired();

            entity.Property(x => x.Notes)
                .HasColumnName("notes");

            entity.Property(x => x.Status)
                .HasColumnName("status")
                .HasColumnType("warehouse_transfer_status_enum")
                .IsRequired();
            entity.Property(x => x.TransferDate)
                .HasColumnName("transfer_date")
                .HasColumnType("timestamp with time zone")
                .IsRequired();

            entity.HasOne<Store>()
                .WithMany()
                .HasForeignKey(x => x.StoreId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.FromWarehouse)
                .WithMany(x => x.WarehouseTransferFroms)
                .HasForeignKey(x => x.FromWarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.ToWarehouse)
                .WithMany(x => x.WarehouseTransferTos)
                .HasForeignKey(x => x.ToWarehouseId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureWarehouseTransferItem(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<WarehouseTransferItem>(entity =>
        {
            entity.ToTable("warehouse_transfer_items");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .HasDefaultValueSql("gen_random_uuid()");

            entity.Property(x => x.WarehouseTransferId)
                .HasColumnName("warehouse_transfer_id")
                .IsRequired();

            entity.Property(x => x.BatchId)
                .HasColumnName("batch_id")
                .IsRequired();

            entity.Property(x => x.TransferQuantity)
                .HasColumnName("transfer_quantity")
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(x => x.Notes)
                .HasColumnName("notes");

            entity.HasOne(x => x.WarehouseTransfer)
                .WithMany(wt => wt.WarehouseTransferItems)
                .HasForeignKey(x => x.WarehouseTransferId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Batch)
                .WithMany(b => b.WarehouseTransferItems)
                .HasForeignKey(x => x.BatchId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureStockMovement(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<StockMovement>(entity =>
        {
            entity.ToTable("stock_movements");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .HasDefaultValueSql("gen_random_uuid()");

            entity.Property(x => x.StoreId)
                .HasColumnName("store_id")
                .IsRequired();

            entity.Property(x => x.WarehouseId)
                .HasColumnName("warehouse_id")
                .IsRequired();

            entity.Property(x => x.ProductId)
                .HasColumnName("product_id")
                .IsRequired();

            entity.Property(x => x.BatchId)
                .HasColumnName("batch_id")
                .IsRequired();

            entity.Property(x => x.MovementType)
                .HasColumnName("movement_type")
                .HasColumnType("stock_movement_type_enum")
                .IsRequired();

            entity.Property(x => x.Quantity)
                .HasColumnName("quantity")
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(x => x.NewBalance)
                .HasColumnName("new_balance")
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(x => x.ReferenceId)
                .HasColumnName("reference_id")
                .IsRequired();

            entity.Property(x => x.Notes)
                .HasColumnName("notes");

            entity.Property(x => x.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne<Store>()
                .WithMany()
                .HasForeignKey(x => x.StoreId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Warehouse)
                .WithMany(w => w.StockMovements)
                .HasForeignKey(x => x.WarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Product)
                .WithMany(p => p.StockMovements)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Batch)
                .WithMany(b => b.StockMovements)
                .HasForeignKey(x => x.BatchId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
