using EventParkingReservation.Models;
using EventParkingReservation.Repositories.Interfaces;
using EventParkingReservation.Services.Interfaces;

namespace EventParkingReservation.Services.Implementations
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repository;


        public CustomerService(
            ICustomerRepository repository)
        {
            _repository = repository;
        }



        public async Task<IEnumerable<Customer>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }



        public async Task<Customer?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }



        public async Task<Customer?> GetByEmailAsync(
            string email)
        {
            return await _repository.GetByEmailAsync(email);
        }



        public async Task AddAsync(Customer customer)
        {
            if (await _repository.EmailExistsAsync(customer.Email))
            {
                throw new Exception(
                    "Email already exists");
            }


            customer.Status = "Active";

            await _repository.AddAsync(customer);
        }



        public async Task UpdateAsync(
            Customer customer)
        {
            await _repository.UpdateAsync(customer);
        }



        public async Task DeleteAsync(int id)
        {
            var customer =
                await _repository.GetByIdAsync(id);


            if (customer == null)
                throw new Exception(
                    "Customer not found");


            await _repository.DeleteAsync(customer);
        }



        public async Task ReactivateAsync(int id)
        {
            var customer =
                await _repository.GetByIdAsync(id);


            if (customer == null)
                throw new Exception(
                    "Customer not found");


            await _repository.ReactivateAsync(customer);
        }



        public async Task<IEnumerable<Customer>>
            SearchAsync(string search)
        {
            return await _repository.SearchAsync(search);
        }
    }
}