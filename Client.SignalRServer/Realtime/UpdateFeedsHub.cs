using Client.Library.Repository.Contracts;
using Microsoft.AspNetCore.SignalR;

namespace Client.SignalRServer.Realtime
{
    public class UpdateFeedsHub : Hub
    {
        private readonly IClientRepository _clientRepository;
        public UpdateFeedsHub(IClientRepository clientRepository)
        {
            _clientRepository = clientRepository;
        }
        public async Task SendClients()
        {
            var clients = _clientRepository.GetClients().Result;
            await Clients.All.SendAsync("ReceivedClients", clients);

            var ClientsDate = _clientRepository.GetClientsDatesGraph().Result;
            await Clients.All.SendAsync("ReceivedDateClients", ClientsDate);

            var ClientsLocation = _clientRepository.GetClientsLocationGraph().Result;
            await Clients.All.SendAsync("ReceivedLocClients", ClientsLocation);
        }
    }
}
