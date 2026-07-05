using DomainLayer.Model;
using DomainLayer.Model.Company;
using DomainLayer.Model.Ticket;
using DomainLayer.Model.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories
{
    public interface IRepositoryWrapper
    {
        public IRepository<Ticket>  Tickets { get; }
        public IRepository<TicketFile> TicketFiles { get; }
        public IRepository<Account> Accounts { get; }
        
        public IRepository<Contact>Contacts{ get; }
        public IRepository<TicketMessage> TicketMessages { get; }
        Task<int> SaveChangesAsync();
        int SaveChanges();
    }
}
