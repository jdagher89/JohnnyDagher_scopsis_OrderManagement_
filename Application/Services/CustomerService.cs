using Core.Domain.Entities;
using Core.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Application.DTOs.Auth.AuthDTOs;
using static Application.DTOs.Customer.CustomerDTOs;
using static Application.DTOs.Order.OrderDTOs;
using static Application.Services.UtilsService;

namespace Application.Services
{
    public class CustomerService
    {
        private readonly ICustomerRepository _customers;
        private readonly IUnitOfWork _uow;

        public CustomerService(ICustomerRepository customers, IUnitOfWork uow)
        {
            _customers = customers;
            _uow = uow;
        }

        public async Task<List<Customer>> GetAllAsync(CancellationToken ct = default)
        {
            return await _customers.ListAsync(ct);
        }

        public async Task<CustomerResponse> AddAsync(CustomerRequest req, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(req.Name)) throw new ArgumentException("Name required");
            if (string.IsNullOrWhiteSpace(req.Email)) throw new ArgumentException("Email required");
            if (string.IsNullOrWhiteSpace(req.Password) || req.Password.Length < 6)
                throw new ArgumentException("Password length >= 6");

            var existing = await _customers.GetByEmailAsync(req.Email.Trim().ToLowerInvariant(), ct);
            if (existing is not null) throw new InvalidOperationException("Email already registered");

            var customer = new Customer(req.Name.Trim(), req.Email.Trim().ToLowerInvariant(),req.MobileNumber);
            await _customers.AddAsync(customer, ct);
            await _uow.SaveChangesAsync(ct);
            return new CustomerResponse(customer.Id, customer.Name, customer.Email, customer.MobileNumber);
        }

        public async Task<CustomerResponse?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var customer = await _customers.GetByIdAsync(id, ct);
            if (customer == null) return null;

            return new CustomerResponse(customer.Id, customer.Name, customer.Email, customer.MobileNumber);
        }

    }
}
