public interface IUserService
{
    Task<IEnumerable<User>> GetAllUsersAsync();
    Task<User?> GetUserByIdAsync(int id);
    Task<UserViewModel?> GetUserViewModelByIdAsync(int id);
}