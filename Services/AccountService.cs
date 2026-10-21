
using CricketScoringApp.Data;
using CricketScoringApp.Data.Entities;
using Dto;
using Microsoft.AspNetCore.Identity;

namespace CricketScoringApp.Services
{

    public interface IAccountService
    {
        public string ProviderName { get; }

        public AccountDTO? GetUserAccount(AccountDTO account);
        public bool Register(AccountDTO account);
    }
    public class AccountService : IAccountService
    {
        private readonly AppDbContext _dbContext;
        private readonly IPasswordHasher<Account> _passwordHasher;
        public string ProviderName => "Sqlite";

        public AccountService(AppDbContext dbContext, IPasswordHasher<Account> passwordHasher)
        {
            _dbContext = dbContext;
            _passwordHasher = passwordHasher;
        }

        public AccountDTO? GetUserAccount(AccountDTO account)
        {

            var normalizedEmail = NormalizeEmail(account.Email);

            var userAccount = _dbContext.Accounts.FirstOrDefault(existing => existing.NormalizedEmail == normalizedEmail);

            if (userAccount is null)
            {
                return null;
            }

            if (_passwordHasher.VerifyHashedPassword(userAccount, userAccount.PasswordHash, account.Password) == PasswordVerificationResult.Failed)
            {
                return null;
            }

            var accountDto = new AccountDTO
            {
                Id = userAccount.Id,
                FirstName = userAccount.FirstName,
                LastName = userAccount.LastName,
                Email = userAccount.Email
            };

            return accountDto;
        }

        public bool Register(AccountDTO account)
        {
            var normalizedEmail = NormalizeEmail(account.Email);

            if (_dbContext.Accounts.Any(existing => existing.NormalizedEmail == normalizedEmail))
            {
                return false;
            }

            var newAccount = new Account
            {
                Id = account.Id,
                FirstName = account.FirstName.Trim(),
                LastName = account.LastName.Trim(),
                Email = account.Email,
                NormalizedEmail = normalizedEmail
            };

            newAccount.PasswordHash = _passwordHasher.HashPassword(newAccount, account.Password);

            _dbContext.Accounts.Add(newAccount);
            _dbContext.SaveChanges();

            return true;
        }

        private static string NormalizeEmail(string email) => email.Trim().ToUpperInvariant();

    }
}