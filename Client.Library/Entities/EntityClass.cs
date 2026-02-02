using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Client.Library.Entities
{
    public class EntityClass
    {
        public string Action{get;set;}
        public bool EditMode { get; set; } = true;
        public string EditTitle
        {
            get { return EditMode == true ? "Edit" : "View"; }
        }
        public string EditAction
        {
            get { return EditMode == true ? "Edit" : "Details"; }
        }
        public string EditIcon
        {
            get { return EditMode == true ? "edit" : "check"; }
        }
    }
}
