using McTools.Xrm.Connection;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using XrmToolBox.Extensibility;
using Microsoft.Identity.Client;

namespace ConnectionReferenceManage
{
    public partial class PluginViewControl : PluginControlBase
    {
        private Settings mySettings;
        private PluginController _controller;

        public PluginViewControl()
        {
            InitializeComponent();
        }

        private void MyPluginControl_Load(object sender, EventArgs e)
        {
            ShowInfoNotification("This is a notification that can lead to XrmToolBox repository", new Uri("https://github.com/MscrmTools/XrmToolBox"));

            // Loads or creates the settings for the plugin
            if (!SettingsManager.Instance.TryLoad(GetType(), out mySettings))
            {
                mySettings = new Settings();

                LogWarning("Settings not found => a new settings file has been created!");
            }
            else
            {
                LogInfo("Settings found and loaded");
            }
        }

        private void tsbClose_Click(object sender, EventArgs e)
        {
            CloseTool();
        }


        /// <summary>
        /// This event occurs when the plugin is closed
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void MyPluginControl_OnCloseTool(object sender, EventArgs e)
        {
            // Before leaving, save the settings
            SettingsManager.Instance.Save(GetType(), mySettings);
        }

        /// <summary>
        /// This event occurs when the connection has been updated in XrmToolBox
        /// </summary>
        public override void UpdateConnection(IOrganizationService newService, ConnectionDetail detail, string actionName, object parameter)
        {
            base.UpdateConnection(newService, detail, actionName, parameter);

            if (mySettings != null && detail != null)
            {
                mySettings.LastUsedOrganizationWebappUrl = detail.WebApplicationUrl;
                LogInfo("Connection has changed to: {0}", detail.WebApplicationUrl);
            }
        }

        private  void BtnSearch_Click(object sender, EventArgs e)
        {
            if (ConnectionDetail == null) return;

            string envId = ConnectionDetail.EnvironmentId;

            // Lanzamos el trabajo asíncrono
            WorkAsync(new WorkAsyncInfo
            {
                Message = "Autenticando en Power Platform...",
                Work = (worker, args) =>
                {
                    // --- PASO A: OBTENER TOKEN DE DATA VERSE (YA LO TENEMOS) ---
                    string dvToken = ConnectionDetail.ServiceClient.CurrentAccessToken;

                    // --- PASO B: OBTENER TOKEN DE POWER PLATFORM (LOGIN INDEPENDIENTE) ---
                    // Usamos MSAL para pedir un token específico para la audiencia de Power Apps
                    // Esto abrirá una ventanita de login si es necesario la primera vez
                    string ppToken = GetPowerPlatformToken(ConnectionDetail.ServiceClient.Authority);

                    // Inicializamos el controlador con el token correcto para la API
                    _controller = new PluginController(Service, envId, ppToken);

                    var references = _controller.GetAllReferences(); // Usa el Service (Dataverse)
                    var connections = _controller.GetAllEnvironmentConnectionsAsync().GetAwaiter().GetResult(); // Usa el ppToken

                    args.Result = new { Refs = references, Conns = connections };
                },
                PostWorkCallBack = (args) =>
                {
                    if (args.Error != null)
                    {
                        MessageBox.Show("Error: " + args.Error.Message);
                        return;
                    }

                    var res = (dynamic)args.Result;
                    gridReferencesConnections.DataSource = res.Refs;
                    gridConnections.DataSource = res.Conns;
                }
            });
        }
        // Método auxiliar para obtener el token de Power Platform sin romper nada
        private string GetPowerPlatformToken(string authority)
        {
            string clientId = "51f81489-12ee-4a9e-aaae-a2591f45987d";

            // CAMBIO CRÍTICO: Pedimos el permiso de usuario explícito
            // Esto obligará a que la ventana de login te pida "Aceptar" el acceso a tus datos
            string[] scopes = new[] {
        "https://service.powerapps.com/user_impersonation"
    };

            var app = PublicClientApplicationBuilder.Create(clientId)
                .WithAuthority(authority)
                .WithRedirectUri("app://58145B91-0C36-4500-8554-080854F2AC97")
                .Build();

            try
            {
                var accounts = app.GetAccountsAsync().GetAwaiter().GetResult();
                // Forzamos que ignore el caché si el token anterior no tenía este scope
                return app.AcquireTokenSilent(scopes, accounts.FirstOrDefault())
                          .ExecuteAsync().GetAwaiter().GetResult().AccessToken;
            }
            catch
            {
                // Al usar SelectAccount y el nuevo scope, aparecerá la lista de permisos
                return app.AcquireTokenInteractive(scopes)
                          .WithPrompt(Prompt.SelectAccount)
                          .ExecuteAsync().GetAwaiter().GetResult().AccessToken;
            }
        }
    }
}