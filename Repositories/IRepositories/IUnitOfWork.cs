namespace Vetfeed.Repositories.IRepositories;

public interface IUnitOfWork : IDisposable
{
    ISupplierRepository Suppliers { get; }
    IProductRepository Products { get; }
    ICustomerRepository Customers { get; }
    IWarehouseRepository Warehouses { get; }
    IPriceRepository Prices { get; }
    IUnitConversionRepository UnitConversions { get; }
    ISupplierProductRepository SupplierProducts { get; }
    IBatchRepository Batches { get; }
    IInventoryRepository Inventories { get; }
    IStockMovementRepository StockMovements { get; }
    IImportReceiptRepository ImportReceipts { get; }
    IImportReceiptItemRepository ImportReceiptItems { get; }
    IWarehouseTransferRepository WarehouseTransfers { get; }
    IWarehouseTransferItemRepository WarehouseTransferItems { get; }
    IReturnReceiptRepository ReturnReceipts { get; }
    IReturnReceiptItemRepository ReturnReceiptItems { get; }
    ISalesInvoiceRepository SalesInvoices { get; }
    ISalesInvoiceItemRepository SalesInvoiceItems { get; }
    IDebtRepository Debts { get; }




    Task<int> CompleteAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
