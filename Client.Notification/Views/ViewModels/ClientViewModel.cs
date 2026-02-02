using Client.Library.Entities;
using System.ComponentModel.DataAnnotations;

namespace Client.Notification.Views.ViewModels
{
    public class ClientViewModel
    {
        [Required, Display(Name = "Current client:")]
        [StringLength(100, ErrorMessage = "{0} must be at least 6 charactor long.", MinimumLength = 6)]
        public string clientName { get; set; }
        [Required, Display(Name = "Locations:")]
        public string Location { get; set; }
        [Required, Display(Name = "Date Registered:")]
        public DateTime RegisteredOn { get; set; }
        public string StatusMessage { get; set; }
    }
}
