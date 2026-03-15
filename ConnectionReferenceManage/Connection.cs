using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConnectionReferenceManage
{
    public class Connection
    {
        public string Id { get; set; } // GUID
        public string DisplayName { get; set; } // Nombre que ve el usuario (ej. el email)
        public string ApiId { get; set; } // ej. shared_httpwithazuread
        public string ResourceUri { get; set; } // La URL a la que apunta (Graph, CRM, etc.)
        public string Status { get; set; } // Connected, Error, etc.
        public string CreatedBy { get; set; }
    }
}
