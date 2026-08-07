using EventParkingReservation.Models;
using EventParkingReservation.Repositories.Interfaces;
using EventParkingReservation.Services.Interfaces;

namespace EventParkingReservation.Services.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repository;


        public CategoryService(
            ICategoryRepository repository)
        {
            _repository = repository;
        }



        // Get all categories
        public async Task<IEnumerable<EventCategory>>
            GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }



        // Get category details
        public async Task<EventCategory?>
            GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }



        // Add category
        public async Task AddAsync(
            EventCategory category)
        {

            bool exists =
                await _repository.CategoryExistsAsync(
                    category.CategoryName);


            if (exists)
            {
                throw new Exception(
                    "Category already exists");
            }


            category.Status = "Active";


            await _repository.AddAsync(category);
        }



        // Update category
        public async Task UpdateAsync(
            EventCategory category)
        {
            await _repository.UpdateAsync(category);
        }



        // Delete category
        public async Task DeleteAsync(int id)
        {
            var category =
                await _repository.GetByIdAsync(id);


            if (category == null)
            {
                throw new Exception(
                    "Category not found");
            }


            await _repository.DeleteAsync(category);
        }



        // Search category
        public async Task<IEnumerable<EventCategory>>
            SearchAsync(string search)
        {
            return await _repository.SearchAsync(search);
        }



        // Activate category
        public async Task ActivateAsync(int id)
        {
            var category =
                await _repository.GetByIdAsync(id);


            if (category == null)
            {
                throw new Exception(
                    "Category not found");
            }


            await _repository.ActivateAsync(category);
        }



        // Deactivate category
        public async Task DeactivateAsync(int id)
        {
            var category =
                await _repository.GetByIdAsync(id);


            if (category == null)
            {
                throw new Exception(
                    "Category not found");
            }


            await _repository.DeactivateAsync(category);
        }



        // Get events by category
        public async Task<IEnumerable<Event>>
            GetEventsByCategoryAsync(
                int categoryId)
        {
            return await _repository
                .GetEventsByCategoryAsync(categoryId);
        }
    }
}