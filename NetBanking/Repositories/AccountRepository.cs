using NetBanking.Data;
using NetBanking.Entities;

namespace NetBanking.Repositories
{
    public class AccountRepository
    {

        private readonly AppDbContext _ctx;

        public AccountRepository(AppDbContext ctx)
        {
            _ctx = ctx;
        }

        public async Task CreateAsync(Account account)
        {
            _ctx.Accounts.Add(account);
            await _ctx.SaveChangesAsync();
        }

        public async Task<Account?> GetByIdAsync(int id)
        {
            return await _ctx.Accounts.FindAsync(id);
      
        }

        public async Task UpdateAsync (Account account)
        {
            _ctx.Accounts.Update(account);
            await _ctx.SaveChangesAsync();
        }
    }
}
