using EventParkingReservation.Data;
using EventParkingReservation.Models;
using EventParkingReservation.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EventParkingReservation.Repositories.Implementations
{
    public class ParkingSlotRepository : IParkingSlotRepository
    {
        private readonly ApplicationDbContext _context;

        public ParkingSlotRepository(
            ApplicationDbContext context)
        {
            _context = context;
        }

        // GET ALL
        public async Task<IEnumerable<ParkingSlot>> GetAllAsync()
        {
            return await _context.ParkingSlots
                .AsNoTracking()
                .OrderBy(p => p.SlotNumber)
                .ToListAsync();
        }

        // GET BY EVENT
        public async Task<IEnumerable<ParkingSlot>>
            GetByEventIdAsync(int eventId)
        {
            return await _context.ParkingSlots
                .AsNoTracking()
                .Where(p => p.EventId == eventId)
                .OrderBy(p => p.SlotNumber)
                .ToListAsync();
        }

        // GET BY ID
        public async Task<ParkingSlot?> GetByIdAsync(int id)
        {
            return await _context.ParkingSlots
                .FirstOrDefaultAsync(
                    p => p.ParkingSlotId == id);
        }

        // CHECK EVENT EXISTS
        public async Task<bool> EventExistsAsync(int eventId)
        {
            return await _context.Events
                .AnyAsync(
                    e => e.EventId == eventId);
        }

        // CHECK DUPLICATE SLOT NUMBER
        public async Task<bool> SlotNumberExistsAsync(
            int eventId,
            string slotNumber,
            int? excludeId = null)
        {
            var query = _context.ParkingSlots
                .Where(p =>
                    p.EventId == eventId &&
                    p.SlotNumber == slotNumber);

            if (excludeId.HasValue)
            {
                query = query.Where(
                    p => p.ParkingSlotId != excludeId.Value);
            }

            return await query.AnyAsync();
        }

        // CHECK RESERVATION
        public async Task<bool> HasReservationAsync(
            int parkingSlotId)
        {
            return await _context.ParkingReservations
                .AnyAsync(
                    p => p.ParkingSlotId == parkingSlotId);
        }

        // ADD
        public async Task AddAsync(
            ParkingSlot parkingSlot)
        {
            await _context.ParkingSlots
                .AddAsync(parkingSlot);

            await _context.SaveChangesAsync();
        }

        // UPDATE
        public async Task UpdateAsync(
            ParkingSlot parkingSlot)
        {
            _context.ParkingSlots
                .Update(parkingSlot);

            await _context.SaveChangesAsync();
        }

        // DELETE
        public async Task DeleteAsync(
            ParkingSlot parkingSlot)
        {
            _context.ParkingSlots
                .Remove(parkingSlot);

            await _context.SaveChangesAsync();
        }
    }
}