using Client.Library.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Client.Library.Repository.Contracts
{
    public interface IClientRepository 
    {
        Task<bool> IsEmailUniqueAsync(string email);
        Task<List<Users>> GetClients();
        Task<List<ClientLocGraph>> GetClientsLocationGraph();
        Task<List<ClientDateGraph>> GetClientsDatesGraph();
        List<Users> GetAll();
        Task AddAsync(Users t);
    }
}
