using EventParkingReservation.Data;
using EventParkingReservation.Models;
using EventParkingReservation.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EventParkingReservation.Repositories.Implementations
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _context;


        public CategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }



        // Get all event categories
        public async Task<IEnumerable<EventCategory>> GetAllAsync()
        {
            return await _context.EventCategories
                .ToListAsync();
        }



        // Get category by id
        public async Task<EventCategory?> GetByIdAsync(int id)
        {
            return await _context.EventCategories
                .Include(c => c.Events)
                .FirstOrDefaultAsync(c => c.CategoryId == id);
        }



        // Add new category
        public async Task AddAsync(EventCategory category)
        {
            await _context.EventCategories
                .AddAsync(category);

            await _context.SaveChangesAsync();
        }



        // Update category
        public async Task UpdateAsync(EventCategory category)
        {
            _context.EventCategories
                .Update(category);

            await _context.SaveChangesAsync();
        }



        // Delete category
        public async Task DeleteAsync(EventCategory category)
        {
            _context.EventCategories
                .Remove(category);

            await _context.SaveChangesAsync();
        }



        // Search category
        public async Task<IEnumerable<EventCategory>> SearchAsync(string search)
        {
            return await _context.EventCategories
                .Where(c =>
                    c.CategoryName.Contains(search))
                .ToListAsync();
        }



        // Check category exists
        public async Task<bool> ExistsAsync(int categoryId)
        {
            return await _context.EventCategories
                .AnyAsync(c => c.CategoryId == categoryId);
        }



        // Check duplicate category name
        public async Task<bool> CategoryExistsAsync(
            string categoryName)
        {
            return await _context.EventCategories
                .AnyAsync(c =>
                    c.CategoryName == categoryName);
        }



        // Get events by category
        public async Task<IEnumerable<Event>> GetEventsByCategoryAsync(
            int categoryId)
        {
            return await _context.Events
                .Where(e =>
                    e.CategoryId == categoryId)
                .ToListAsync();
        }



        // Activate category
        public async Task ActivateAsync(EventCategory category)
        {
            category.Status = "Active";

            _context.EventCategories
                .Update(category);

            await _context.SaveChangesAsync();
        }



        // Deactivate category
        public async Task DeactivateAsync(EventCategory category)
        {
            category.Status = "Inactive";

            _context.EventCategories
                .Update(category);

            await _context.SaveChangesAsync();
        }
    }
}