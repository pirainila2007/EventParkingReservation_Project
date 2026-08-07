using EventParkingReservation.Data;
using EventParkingReservation.Models;
using EventParkingReservation.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EventParkingReservation.Repositories.Implementations
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly ApplicationDbContext _context;


        public CustomerRepository(ApplicationDbContext context)
        {
            _context = context;
        }


        // Get all customers (Admin search)
        public async Task<IEnumerable<Customer>> GetAllAsync()
        {
            return await _context.Customers
                .ToListAsync();
        }


        // Get customer by id
        public async Task<Customer?> GetByIdAsync(int id)
        {
            return await _context.Customers
                .Include(c => c.Bookings)
                .FirstOrDefaultAsync(c => c.CustomerId == id);
        }


        // Find customer by email
        public async Task<Customer?> GetByEmailAsync(string email)
        {
            return await _context.Customers
                .FirstOrDefaultAsync(c => c.Email == email);
        }


        // Register customer
        public async Task AddAsync(Customer customer)
        {
            await _context.Customers.AddAsync(customer);

            await _context.SaveChangesAsync();
        }


        // Update profile
        public async Task UpdateAsync(Customer customer)
        {
            _context.Customers.Update(customer);

            await _context.SaveChangesAsync();
        }


        // Deactivate customer
        public async Task DeleteAsync(Customer customer)
        {
            customer.Status = "Deactivated";

            _context.Customers.Update(customer);

            await _context.SaveChangesAsync();
        }


        // Reactivate customer
        public async Task ReactivateAsync(Customer customer)
        {
            customer.Status = "Active";

            _context.Customers.Update(customer);

            await _context.SaveChangesAsync();
        }


        // Check email duplicate
        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Customers
                .AnyAsync(c => c.Email == email);
        }


        // Check customer exists
        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Customers
                .AnyAsync(c => c.CustomerId == id);
        }


        // Search customers
        public async Task<IEnumerable<Customer>> SearchAsync(string search)
        {
            return await _context.Customers
                .Where(c =>
                    c.Name.Contains(search) ||
                    c.Email.Contains(search))
                .ToListAsync();
        }
    }
}