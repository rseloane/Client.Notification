using Client.Library;
using Client.Library.Entities;
using Client.Library.Repository;
using Client.Library.Repository.Contracts;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace Client.Library.Repository
{
    public class ClientRepository : IClientRepository
    {
        private readonly ClientDatabaseContext _clientDatabaseContext;
        private readonly IConfiguration _configuration;
        public ClientRepository(ClientDatabaseContext clientDatabaseContext,
            IConfiguration configuration)
        {
            _configuration = configuration;
            _clientDatabaseContext = clientDatabaseContext;
        }
        public async Task<bool> IsEmailUniqueAsync(string clientname)
        {
            return await _clientDatabaseContext.Users.Where(x => x.ClientName == clientname).CountAsync() > 0;
        }
        public async Task<List<Users>> GetClients()
        {
            //taking only five for visibility on testing purpose to see changes refelecting immediately.
            var clientList =  _clientDatabaseContext.Users.Take(5).ToList();
            foreach (var prod in clientList)
            {
                _clientDatabaseContext.Entry(prod).Reload();
            }
            return clientList;
        }

        public async  Task<List<ClientLocGraph>> GetClientsLocationGraph()
        {
            var productsForGraph = new List<ClientLocGraph>();

           var clientList =  await _clientDatabaseContext.Users.GroupBy(p => p.location)
                .Select(g => new ClientLocGraph
                {
                    Location = g.Key,
                    Clients = g.Count()
                }).ToListAsync();
            return clientList;
        }

        public async Task<List<ClientDateGraph>> GetClientsDatesGraph()
        {
            List<ClientDateGraph> productsForGraph = new List<ClientDateGraph>();

            var clientList = await _clientDatabaseContext.Users.GroupBy(p => p.RegisteredOn)
                 .Select(g => new ClientDateGraph
                 {
                     RegisteredOn = g.Key,
                     Clients = g.Count()
                 }).ToListAsync();
            return clientList;
        }

        public List<Users> GetAll()
        {
            var clientList = new List<Users>();
            var connectionString = _configuration.GetConnectionString("Database");

            using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("Database")))
            {
                conn.Open();

                SqlDependency.Start(connectionString);
               // var query = await _ClientDatabaseContext.Users.ToListAsync();
                string commandText = "select TOP 5 ClientName, location, RegisteredOn from dbo.Users";

                SqlCommand cmd = new SqlCommand(commandText, conn);

                SqlDependency dependency = new SqlDependency(cmd);

                dependency.OnChange += new OnChangeEventHandler(dbChangeNotification);

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    var client = new Users
                    {
                        //Id = reader["Id"].ToString(),
                        ClientName = reader["ClientName"].ToString(),
                        location = reader["location"].ToString(),
                        RegisteredOn = (DateTime)reader["RegisteredOn"]
                    };

                    clientList.Add(client);
                }
            }

            return clientList;
        }
        public async Task AddAsync(Users t)
        {
             await _clientDatabaseContext.AddAsync(t);
            
        }

        private void dbChangeNotification(object sender, SqlNotificationEventArgs e)
        {
            //_ClientDatabaseContext.Clients.All.SendAsync("refreshEmployees");
        }
    }
}
