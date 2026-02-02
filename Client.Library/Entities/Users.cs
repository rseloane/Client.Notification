using System;
using System.Collections.Generic;
using System.Text;

namespace Client.Library.Entities
{
    public class Users : BaseEntity
    {
        public string ClientName { get; set; }
        public string location { get; set; }
        public DateTime RegisteredOn { get; set; }
    }
}
