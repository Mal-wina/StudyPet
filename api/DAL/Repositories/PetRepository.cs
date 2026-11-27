using StudyPet.Models;
using Microsoft.EntityFrameworkCore;
using StudyPet.Enums;

namespace StudyPet.DAL.Repositories;

public class PetRepository : IPetRepository
{
    private readonly StudyPetDbContext _db;
    private readonly ILogger<PetRepository> _logger;

    public PetRepository(StudyPetDbContext db, ILogger<PetRepository> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<Pet?> GetPetByIdAsync(int id)
    {
        try
        {
            return await _db.Pets.FindAsync(id);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "[PetRepository] Pet FindAsync(id) failed when GetPetById for PetId {PetId}", id);
            return null;
        }

    }

    public async Task<List<Pet>?> GetAllAsync()
    {
        try
        {
            return await _db.Pets.ToListAsync();
        }
        catch (Exception e)
        {
            _logger.LogError(e, "[PetRepository] Pet ToListAsync() failed when GetAllAsync");
            return null;
        }
    }


    public async Task<Pet?> GetPetByUserIdAsync(string userId)
    {
        try
        {
            var pet = await _db.Pets.FirstOrDefaultAsync(p => p.UserId == userId);
            if (pet == null)
            {
                _logger.LogInformation("[PetRepository] found no pet for user with UserId {UserId}", userId);
                return null;
            }
            return pet;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "[PetRepository] something went wrong when fetching pet belonging to UserId {UserId}", userId);
            return null;
        }

    }

    public async Task<bool> DeleteAsync(int id)
    {
        try
        {
            var pet = await _db.Pets.FindAsync(id);
            if (pet == null)
            {
                _logger.LogError("[PetRepository] pet not found for the PetId {PetId}", id);
                return false;
            }

            _db.Pets.Remove(pet);
            await _db.SaveChangesAsync();
            return true;

        }
        catch (Exception e)
        {
            _logger.LogError(e, "[PetRepository] pet deletion failed for the PetId {PetId}", id);
            return false;
        }
    }

    public async Task<bool> CreateAsync(Pet pet)
    {
        try
        {
            _db.Add(pet);
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "[PetRepository] Pet creation failed for user with userId {UserId}", pet.UserId);
            return false;
        }
    }

    public async Task<bool> UpdateAsync(Pet pet)
    {
        try
        {
            _db.Update(pet);
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "[PetRepository] Pet Update failed when updating Pet with PetId {PetId}", pet.Id);
            return false;

        }
    }

    public async Task<FeedPetResult> FeedPetAsync(int petId, int cost, int weightGain)
    {
        try
        {
            var pet = await _db.Pets
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.Id == petId);

            if (pet == null)
            {
                return FeedPetResult.PetNotFound;
            }

            if (pet.User.Wallet < cost)
            {
                return FeedPetResult.NotEnoughMoney;
            }

            pet.User.Wallet -= cost;
            pet.WeightGrams += weightGain;

            _db.FeedingLog.Add(new FeedingLog
            {
                PetId = petId,
                CoinsSpent = cost,
                WeightGained = weightGain
            });

            await _db.SaveChangesAsync();
            return FeedPetResult.Success;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "[PetRepository] FeedPetAsync failed for PetId {PetId}", petId);
            return FeedPetResult.Failed;
        }

    }
}