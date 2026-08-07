using EventParkingReservation.Data;
using EventParkingReservation.Models;
using EventParkingReservation.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EventParkingReservation.Repositories.Implementations
{
    public class ParkingSlotRepository : IParkingSlotRepository
    {
        private readonly ApplicationDbContext _context;


        public ParkingSlotRepository(ApplicationDbContext context)
        {
            _context = context;
        }



        // Get all parking slots
        public async Task<IEnumerable<ParkingSlot>> GetAllAsync()
        {
            return await _context.ParkingSlots
                .Include(p => p.Event)
                .ToListAsync();
        }



        // Get parking slot by id
        public async Task<ParkingSlot?> GetByIdAsync(int id)
        {
            return await _context.ParkingSlots
                .Include(p => p.Event)
                .FirstOrDefaultAsync(p =>
                    p.ParkingSlotId == id);
        }



        // Get parking slots by event
        public async Task<IEnumerable<ParkingSlot>>
            GetByEventAsync(int eventId)
        {
            return await _context.ParkingSlots
                .Where(p =>
                    p.EventId == eventId)
                .ToListAsync();
        }



        // Get available parking slots
        public async Task<IEnumerable<ParkingSlot>>
            GetAvailableSlotsAsync(int eventId)
        {
            return await _context.ParkingSlots
                .Where(p =>
                    p.EventId == eventId &&
                    p.Status == "Available")
                .ToListAsync();
        }



        // Add parking slot
        public async Task AddAsync(ParkingSlot slot)
        {
            await _context.ParkingSlots
                .AddAsync(slot);

            await _context.SaveChangesAsync();
        }



        // Add multiple parking slots
        public async Task AddRangeAsync(
            IEnumerable<ParkingSlot> slots)
        {
            await _context.ParkingSlots
                .AddRangeAsync(slots);

            await _context.SaveChangesAsync();
        }



        // Update parking slot
        public async Task UpdateAsync(ParkingSlot slot)
        {
            _context.ParkingSlots
                .Update(slot);

            await _context.SaveChangesAsync();
        }



        // Reserve parking slot
        public async Task ReserveAsync(
            int parkingSlotId)
        {
            var slot = await _context.ParkingSlots
                .FirstOrDefaultAsync(p =>
                    p.ParkingSlotId == parkingSlotId);


            if (slot != null)
            {
                slot.Status = "Reserved";

                _context.ParkingSlots.Update(slot);

                await _context.SaveChangesAsync();
            }
        }



        // Release parking slot
        public async Task ReleaseAsync(
            int parkingSlotId)
        {
            var slot = await _context.ParkingSlots
                .FirstOrDefaultAsync(p =>
                    p.ParkingSlotId == parkingSlotId);


            if (slot != null)
            {
                slot.Status = "Available";

                _context.ParkingSlots.Update(slot);

                await _context.SaveChangesAsync();
            }
        }



        // Delete parking slot
        public async Task DeleteAsync(
            ParkingSlot slot)
        {
            _context.ParkingSlots
                .Remove(slot);

            await _context.SaveChangesAsync();
        }



        // Check parking slot exists
        public async Task<bool> ExistsAsync(
            int parkingSlotId)
        {
            return await _context.ParkingSlots
                .AnyAsync(p =>
                    p.ParkingSlotId == parkingSlotId);
        }



        // Check parking availability
        public async Task<bool>
            IsAvailableAsync(int parkingSlotId)
        {
            return await _context.ParkingSlots
                .AnyAsync(p =>
                    p.ParkingSlotId == parkingSlotId &&
                    p.Status == "Available");
        }



        // Count available slots
        public async Task<int>
            CountAvailableSlotsAsync(int eventId)
        {
            return await _context.ParkingSlots
                .CountAsync(p =>
                    p.EventId == eventId &&
                    p.Status == "Available");
        }
    }
}
