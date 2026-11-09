using BasicStudyPet.Enums;
using BasicStudyPet.Models;

namespace BasicStudyPet.DAL.Repositories;


public interface IPetRepository
{
    Task<Pet?> GetPetByIdAsync(int id);
    Task<List<Pet>?> GetAllAsync();
    Task<Pet?> GetPetByUserIdAsync(string userId);

    Task<bool> DeleteAsync(int id);
    Task<bool> CreateAsync(Pet pet);
    Task<bool> UpdateAsync(Pet pet);
    Task<FeedPetResult> FeedPetAsync(int petId, int cost, int weightGain);

}