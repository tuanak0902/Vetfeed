using Vetfeed.DTOs;
using Vetfeed.Models;
using Vetfeed.Repositories.IRepositories;
using Vetfeed.Enums;
using Vetfeed.StoreContext;
using Vetfeed.Services.IServices;
using Vetfeed.Helpers;

namespace Vetfeed.Services;

public class CustomerService : ICustomerService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IStoreProvider _storeProvider;

    public CustomerService(IUnitOfWork unitOfWork, IStoreProvider storeProvider)
    {
        _unitOfWork = unitOfWork;
        _storeProvider = storeProvider;
    }

    public async Task<PaginatedList<CustomerDto>> GetCustomersAsync(CustomerFilterDto filter)
    {
        var pagedCustomers = await _unitOfWork.Customers.GetPagedAsync(filter);
        
        return new PaginatedList<CustomerDto>
        {
            Items = pagedCustomers.Items.Select(MapToDto),
            TotalCount = pagedCustomers.TotalCount,
            PageNumber = pagedCustomers.PageNumber,
            PageSize = pagedCustomers.PageSize
        };
    }

    public async Task<CustomerDto?> GetCustomerByIdAsync(Guid id)
    {
        var customer = await _unitOfWork.Customers.GetByIdAsync(id);
        return customer == null ? null : MapToDto(customer);
    }

    public async Task<CustomerDto> CreateCustomerAsync(CustomerCreateDto dto)
    {
        if (await _unitOfWork.Customers.ExistsByCodeAsync(dto.CustomerCode))
            throw new Exception("Customer code already exists.");

        if (await _unitOfWork.Customers.ExistsByNameAsync(dto.CustomerName))
            throw new Exception("Customer name already exists.");

        var storeId = _storeProvider.StoreId ?? Guid.Empty;

        var customer = new Customer
        {
            Id = Guid.NewGuid(),
            StoreId = storeId,
            CustomerCode = dto.CustomerCode,
            CustomerName = dto.CustomerName,
            PhoneNumber = dto.PhoneNumber,
            Address = dto.Address,
            CustomerType = dto.CustomerType,
            DebtLimit = dto.DebtLimit,
            Notes = dto.Notes,
            Status = dto.Status,
            CreatedAt = DateTime.UtcNow,
            TotalPurchaseAmount = 0,
            CurrentDebtAmount = 0
        };

        await _unitOfWork.Customers.AddAsync(customer);
        await _unitOfWork.CompleteAsync();

        return MapToDto(customer);
    }

    public async Task UpdateCustomerAsync(Guid id, CustomerUpdateDto dto)
    {
        var customer = await _unitOfWork.Customers.GetByIdAsync(id);
        if (customer == null) throw new Exception("Customer not found.");

        if (await _unitOfWork.Customers.ExistsByCodeAsync(dto.CustomerCode, id))
            throw new Exception("Customer code already exists.");

        if (await _unitOfWork.Customers.ExistsByNameAsync(dto.CustomerName, id))
            throw new Exception("Customer name already exists.");

        customer.CustomerCode = dto.CustomerCode;
        customer.CustomerName = dto.CustomerName;
        customer.PhoneNumber = dto.PhoneNumber;
        customer.Address = dto.Address;
        customer.CustomerType = dto.CustomerType;
        customer.DebtLimit = dto.DebtLimit;
        customer.Notes = dto.Notes;
        customer.Status = dto.Status;

        _unitOfWork.Customers.Update(customer);
        await _unitOfWork.CompleteAsync();
    }

    public async Task DeleteCustomerAsync(Guid id)
    {
        var customer = await _unitOfWork.Customers.GetByIdAsync(id);
        if (customer == null) throw new Exception("Customer not found.");

        if (await _unitOfWork.Customers.HasDependenciesAsync(id))
            throw new Exception("Cannot delete customer as it is referenced in invoices or other transactions.");

        customer.Status = CustomerStatusEnum.DELETED;
        _unitOfWork.Customers.Update(customer);
        await _unitOfWork.CompleteAsync();
    }

    private CustomerDto MapToDto(Customer customer)
    {
        return new CustomerDto
        {
            Id = customer.Id,
            CustomerCode = customer.CustomerCode,
            CustomerName = customer.CustomerName,
            PhoneNumber = customer.PhoneNumber,
            Address = customer.Address,
            CustomerType = customer.CustomerType,
            DebtLimit = customer.DebtLimit,
            TotalPurchaseAmount = customer.TotalPurchaseAmount,
            CurrentDebtAmount = customer.CurrentDebtAmount,
            Status = customer.Status,
            Notes = customer.Notes,
            CreatedAt = customer.CreatedAt
        };
    }
}
