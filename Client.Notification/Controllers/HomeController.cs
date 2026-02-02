using AutoMapper;
using Client.Library;
using Client.Library.Entities;
using Client.Library.Repository.Contracts;
using Client.Notification.MiddlewareApi;
using Client.Notification.Models;
using Client.Notification.Views.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Client.Notification.Controllers
{
    public class HomeController : Controller
    {
        private readonly ClientsServiceApi _clientServiceApi;
        //private readonly IMapper _mapper;
        public HomeController(ClientsServiceApi clientServiceApi)
        {
            _clientServiceApi = clientServiceApi;
        }
        public IActionResult Index()
        {
            //var clients =  _clientRepository.GetAll();
            //var lsitClients = _mapper.Map<List<ClientViewModel>>(clients);
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var view = new ClientViewModel();
            return View(view);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody]ClientViewModel viewModel)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    
                    var newUser = new Users();
                    newUser.ClientName = viewModel.clientName;
                    newUser.location = viewModel.Location;
                    newUser.RegisteredOn = viewModel.RegisteredOn;

                    //var newUsers = _mapper.Map<Users, ClientViewModel>(newUser);
                    await _clientServiceApi.CreateClient(newUser);
                    
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    return BadRequest(ModelState);
                }
            }
            catch (Exception ex)
            {
                // _logger.LogError($"Failed to save a new order: {ex}");
            }

            return BadRequest("Failed to save new user");
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
