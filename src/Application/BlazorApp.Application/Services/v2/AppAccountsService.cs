#nullable enable
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Common.v2.Interfaces.Services;
using BlazorApp.Domain.Models.v2;
using MongoDB.Driver;

namespace BlazorApp.Application.Services.v2
{
    public class AppAccountsService : IAppAccountsService
    {
        private readonly IApplicationDbContext _context;

        public AppAccountsService(IApplicationDbContext context)
        {
            _context = context;
        }

        public List<AppAccounts> Get()
        {
            return _context.AppAccounts.Find(FilterDefinition<AppAccounts>.Empty).ToList();
        }

        public AppAccounts? Get(string id)
        {
            return _context.AppAccounts.Find(x => x.Id == id).FirstOrDefault();
        }

        public AppAccounts Create(AppAccounts appAccounts)
        {
            _context.AppAccounts.InsertOne(appAccounts);
            return appAccounts;
        }

        public void Update(string id, AppAccounts updatedAppAccounts)
        {
            _context.AppAccounts.ReplaceOne(x => x.Id == id, updatedAppAccounts);
        }

        public void Delete(AppAccounts appAccountsForDeletion)
        {
            if (appAccountsForDeletion.Id != null)
            {
                Delete(appAccountsForDeletion.Id);
            }
        }

        public void Delete(string id)
        {
            _context.AppAccounts.DeleteOne(x => x.Id == id);
        }
    }
}