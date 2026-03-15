using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;


namespace ConnectionReferenceManage
{
    public class PluginController
    {
        private readonly IOrganizationService _sdkService;
        private readonly string _environmentId;
        private readonly string _accessToken;

        public PluginController(IOrganizationService sdkService, string environmentId, string accessToken)
        {
            _sdkService = sdkService;
            _environmentId = environmentId;
            _accessToken = accessToken;
        }

        // --- MÉTODOS DE API EXTERNA (Power Platform BAP) ---

        public async Task<List<Connection>> GetAllEnvironmentConnectionsAsync()
        {
            var connections = new List<Connection>();

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);

                // 1. PRIMERO: LISTAMOS LOS ENTORNOS DISPONIBLES PARA EL TOKEN ACTUAL
                // Esta ruta es global y no debería dar 404 nunca si el token es válido
                string discoveryUrl = "https://api.powerapps.com/providers/Microsoft.PowerApps/environments?api-version=2016-11-01";
                var discoveryResponse = await client.GetAsync(discoveryUrl);

                if (!discoveryResponse.IsSuccessStatusCode)
                {
                    var err = await discoveryResponse.Content.ReadAsStringAsync();
                    throw new Exception($"Error en Discovery (¿Token caducado?): {err}");
                }

                var discoveryContent = await discoveryResponse.Content.ReadAsStringAsync();
                var discoveryJson = JObject.Parse(discoveryContent);

                // Buscamos cuál es el ID real que la API usa para tu entorno actual
                // Comparamos por el nombre amigable o buscamos el primero disponible
                string realEnvName = "";
                if (discoveryJson["value"] != null)
                {
                    // Intentamos encontrar el entorno que coincida con nuestro GUID o el primero
                    foreach (var env in discoveryJson["value"])
                    {
                        string name = env["name"]?.ToString(); // Este es el ID que necesitamos
                                                               // Si el GUID de XrmToolBox está contenido en el nombre, ese es nuestro hombre
                        if (name.Contains(_environmentId.Trim()))
                        {
                            realEnvName = name;
                            break;
                        }
                    }

                    // Si no lo encontramos por GUID, tomamos el primero de la lista para probar
                    if (string.IsNullOrEmpty(realEnvName))
                        realEnvName = discoveryJson["value"][0]["name"]?.ToString();
                }

                if (string.IsNullOrEmpty(realEnvName))
                    throw new Exception("La API no devolvió ningún entorno accesible para este usuario.");

                // 2. SEGUNDO: AHORA SÍ, BUSCAMOS LAS CONEXIONES CON EL ID REAL
                string finalUrl = $"https://api.powerapps.com/providers/Microsoft.PowerApps/environments/{realEnvName}/connections?api-version=2016-11-01";

                var response = await client.GetAsync(finalUrl);
                if (!response.IsSuccessStatusCode)
                {
                    var errorBody = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Error final con ID {realEnvName}: {errorBody}");
                }

                var content = await response.Content.ReadAsStringAsync();
                var json = JObject.Parse(content);

                if (json["value"] != null)
                {
                    foreach (var item in json["value"])
                    {
                        connections.Add(new Connection
                        {
                            Id = item["name"]?.ToString(),
                            DisplayName = item["properties"]?["displayName"]?.ToString(),
                            ApiId = item["properties"]?["apiId"]?.ToString(),
                            Status = item["properties"]?["statuses"]?[0]?["status"]?.ToString(),
                            ResourceUri = item["properties"]?["connectionParameters"]?["token:resourceUri"]?["values"]?[0]?["value"]?.ToString()
                        });
                    }
                }
            }
            return connections;
        }

        // --- MÉTODOS DE DATAVERSE (SDK) ---

        // NUEVO: Para llenar el ComboBox de soluciones en la vista
        public List<ReferenceConnection> GetAllReferences()
        {
            var references = new List<ReferenceConnection>();

            // Traemos todas las filas de la tabla sin filtros de solución
            var query = new QueryExpression("connectionreference")
            {
                ColumnSet = new ColumnSet("connectionreferencelogicalname", "connectionreferencedisplayname", "connectorid", "connectionid", "description")
            };

            // Opcional: Ordenar por nombre para que sea legible
            query.AddOrder("connectionreferencedisplayname", OrderType.Ascending);

            var result = _sdkService.RetrieveMultiple(query);

            foreach (var entity in result.Entities)
            {
                references.Add(new ReferenceConnection
                {
                    Id = entity.Id,
                    LogicalName = entity.GetAttributeValue<string>("connectionreferencelogicalname"),
                    DisplayName = entity.GetAttributeValue<string>("connectionreferencedisplayname"),
                    ConnectorId = entity.GetAttributeValue<string>("connectorid"),
                    CurrentConnectionId = entity.GetAttributeValue<string>("connectionid"),
                    Description = entity.GetAttributeValue<string>("description")
                });
            }

            return references;
        }

        // NUEVO: El método para guardar los cambios
        public void UpdateReferenceConnection(Guid referenceGuid, string newConnectionId)
        {
            Entity connRef = new Entity("connectionreference", referenceGuid);
            connRef["connectionid"] = newConnectionId;
            _sdkService.Update(connRef);
        }
    }
}
