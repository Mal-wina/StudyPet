using StudyPet.Models;

namespace StudyPet.DAL.Repositories;


public interface IUserRepository
{
    Task<User?> GetUserByIdAsync(string id);
    Task<User?> GetUserWithPetByIdAsync(string id);
    Task<User?> GetUserByEmailAsync(string email);
    Task<bool> UpdateAsync(User user);

}
