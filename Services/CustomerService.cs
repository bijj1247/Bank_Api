using Bank_API.DTOs.Customer;
using Bank_API.DTOs.Response;
using Bank_API.Models;
using Bank_API.Repositories;
using Bank_API.Repositories.Interfaces;
using Bank_API.Services.Interfaces;
using Bank_API.Exceptions;
using System.Data;
using System.Reflection.Metadata.Ecma335;
namespace Bank_API.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IUserRepository _userRepository;
        private readonly IAddressRepository _addressRepository;
        private readonly IRoleRepository _roleRepository;
        public CustomerService(ICustomerRepository customerRepository, IUserRepository userRepository, IAddressRepository addressRepository, IRoleRepository roleRepository)
        {
            _customerRepository = customerRepository;
            _userRepository = userRepository;
            _addressRepository = addressRepository;
            _roleRepository = roleRepository;
        }

        public async Task<IEnumerable<CustomerResponseDTO>> GetAllCustomersAsync()
        {
            var customers =  await _customerRepository.GetAllCustomersAsync();
            return customers.Select(MapToResponseDTO);
        }
        public async Task<CustomerResponseDTO?> GetCustomerByIdAsync(int customerId)
        {
            var customer = await _customerRepository.GetCustomerByIdAsync(customerId);
            if (customer == null) return null;
            return MapToResponseDTO(customer);
        }

        //creatign a customer with address + customer + user ---
        public async Task<CustomerResponseDTO> RegisterCustomerAsync(CreateCustomerDTO dto)
        {
            if (await _userRepository.UserExistsAsync(dto.Username))
                throw new ConflictException($"Username '{dto.Username}' is already taken");

            // Check if email already exists
            if (await _customerRepository.CustomerExistsAsync(dto.EmailId))
                throw new ConflictException($"Email '{dto.EmailId}' is already registered");

            // Validate age — must be at least 18 years old
            var age = DateTime.UtcNow.Year - dto.DateOfBirth.Year;
            if (age < 18)
                throw new BadRequestException("Customer must be at least 18 years old");

            var address = new Address
            {
                Street = dto.Street,
                City = dto.City,
                State = dto.State,
                Pincode = dto.Pincode
            };
            var createdAddress = await _addressRepository.AddAddressAsync(address);

            var role = await _roleRepository.GetRoleByNameAsync("Customer")
                ?? throw new NotFoundException("Customer role not found");
            var user = new User
            {
                Username = dto.Username,
                Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                RoleId = role.RoleId
            };
            var createdUser = await _userRepository.AddUserAsync(user);

            // Step 3 — Create Customer linking Address and User
            var customer = new Customer
            {
                EmailId = dto.EmailId,
                ContactNo = dto.ContactNo,
                DateOfBirth = dto.DateOfBirth,
                UserId = createdUser.UserId,
                AddressId = createdAddress.AddressId
            };
            var createdCustomer = await _customerRepository.AddCustomerAsync(customer);
            //_userRepository.AddUserAsync()
            // Fetch full customer with nav properties for response
            var fullCustomer = await _customerRepository.GetCustomerByIdAsync(createdCustomer.CustomerId);
            return MapToResponseDTO(fullCustomer!);
        }


        public async Task<CustomerResponseDTO?> UpdateCustomerAsync(int customerId, UpdateCustomerDTO dto)
        {
            var updatedCustomer = await _customerRepository.UpdateCustomerAsync(
                customerId,
                dto.EmailId,
                dto.ContactNo,
                dto.DateOfBirth,
                dto.City,
                dto.State,
                dto.Pincode
            );

            return updatedCustomer == null ? throw new NotFoundException($"Customer with ID {customerId} not found") : MapToResponseDTO(updatedCustomer);
        }
        public async Task<bool> DeleteCustomerAsync(int customerId)
        {
            var result = await _customerRepository.DeleteCustomerAsync(customerId);
            if (!result)
                throw new NotFoundException($"Customer with ID {customerId} not found");
            return result;
        }

        private CustomerResponseDTO MapToResponseDTO(Customer customer)
        {
            return new CustomerResponseDTO
            {
                CustomerId = customer.CustomerId,
                EmailId = customer.EmailId,
                ContactNo = customer.ContactNo,
                DateOfBirth = customer.DateOfBirth,
                City = customer.Address.City,
                State = customer.Address.State,
                Street = customer.Address.Street, 
                Pincode = customer.Address.Pincode,
                Username = customer.User.Username,
                RoleName = customer.User.Role.Name
            };
        }


    }
}
