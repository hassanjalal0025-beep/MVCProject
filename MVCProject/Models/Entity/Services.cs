using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;               // ✅ Needed for FirstOrDefaultAsync, SaveChangesAsync
using MVCProject.Models;                          // ✅ ApplicationDbContext
using MVCProject.Models.Entity;                   // ✅ Users
using MVCProject.ViewModel;                       // ✅ LoginViewModel, RegisterViewModel

namespace MVCProject.Services
{
    public class AccountService
    {
        private readonly ApplicationDbContext _context;

        public AccountService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> LoginAsync(LoginViewModel viewModel)
        {
            var user = await _context.User
    .FirstOrDefaultAsync(u => u.Username == viewModel.Username && u.Password == viewModel.Password);

            return user != null;
        }

        public async Task<bool> RegisterAsync(RegisterViewModel viewModel)
        {
            var user = new User
            {
                Username = viewModel.Username,
                Password = viewModel.Password,
                RoleId = viewModel.RoleId
            };

            _context.User.Add(user);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}