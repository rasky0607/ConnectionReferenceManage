using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConnectionReferenceManage
{
    public class ReferenceConnection
    {
        public Guid Id { get; set; } // GUID en Dataverse
        public string LogicalName { get; set; }
        public string DisplayName { get; set; }
        public string ConnectorId { get; set; } // El tipo de conector que requiere
        public string CurrentConnectionId { get; set; } // El ID de la conexión vinculada (string)
        public string Description { get; set; }
    }
}
