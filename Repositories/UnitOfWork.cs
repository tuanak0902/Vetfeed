using Vetfeed.Data;
using Vetfeed.Repositories.IRepositories;

namespace Vetfeed.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly VetFeedDbContext _context;
    private ISupplierRepository? _suppliers;
    private IProductRepository? _products;
    private IPriceRepository? _prices;
    private IUnitConversionRepository? _unitConversions;
    private ICustomerRepository? _customers;
    private IWarehouseRepository? _warehouses;
    private ISupplierProductRepository? _supplierProducts;
    private IBatchRepository? _batches;
    private IInventoryRepository? _inventories;
    private IStockMovementRepository? _stockMovements;
    private IImportReceiptRepository? _importReceipts;
    private IImportReceiptItemRepository? _importReceiptItems;
    private IWarehouseTransferRepository? _warehouseTransfers;
    private IWarehouseTransferItemRepository? _warehouseTransferItems;
    private IReturnReceiptRepository? _returnReceipts;
    private IReturnReceiptItemRepository? _returnReceiptItems;
    private ISalesInvoiceRepository? _salesInvoices;
    private ISalesInvoiceItemRepository? _salesInvoiceItems;
    private IDebtRepository? _debts;





    public UnitOfWork(VetFeedDbContext context)
    {
        _context = context;
    }

    public ISupplierRepository Suppliers => _suppliers ??= new SupplierRepository(_context);
    public IProductRepository Products => _products ??= new ProductRepository(_context);
    public IPriceRepository Prices => _prices ??= new PriceRepository(_context);
    public IUnitConversionRepository UnitConversions => _unitConversions ??= new UnitConversionRepository(_context);
    public ICustomerRepository Customers => _customers ??= new CustomerRepository(_context);
    public IWarehouseRepository Warehouses => _warehouses ??= new WarehouseRepository(_context);
    public ISupplierProductRepository SupplierProducts => _supplierProducts ??= new SupplierProductRepository(_context);
    public IBatchRepository Batches => _batches ??= new BatchRepository(_context);
    public IInventoryRepository Inventories => _inventories ??= new InventoryRepository(_context);
    public IStockMovementRepository StockMovements => _stockMovements ??= new StockMovementRepository(_context);
    public IImportReceiptRepository ImportReceipts => _importReceipts ??= new ImportReceiptRepository(_context);
    public IImportReceiptItemRepository ImportReceiptItems => _importReceiptItems ??= new ImportReceiptItemRepository(_context);
    public IWarehouseTransferRepository WarehouseTransfers => _warehouseTransfers ??= new WarehouseTransferRepository(_context);
    public IWarehouseTransferItemRepository WarehouseTransferItems => _warehouseTransferItems ??= new WarehouseTransferItemRepository(_context);
    public IReturnReceiptRepository ReturnReceipts => _returnReceipts ??= new ReturnReceiptRepository(_context);
    public IReturnReceiptItemRepository ReturnReceiptItems => _returnReceiptItems ??= new ReturnReceiptItemRepository(_context);
    public ISalesInvoiceRepository SalesInvoices => _salesInvoices ??= new SalesInvoiceRepository(_context);
    public ISalesInvoiceItemRepository SalesInvoiceItems => _salesInvoiceItems ??= new SalesInvoiceItemRepository(_context);
    public IDebtRepository Debts => _debts ??= new DebtRepository(_context);





    public async Task<int> CompleteAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        if (_context.Database.CurrentTransaction != null)
            await _context.Database.CurrentTransaction.CommitAsync();
    }

    public async Task RollbackTransactionAsync()
    {
        if (_context.Database.CurrentTransaction != null)
            await _context.Database.CurrentTransaction.RollbackAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
