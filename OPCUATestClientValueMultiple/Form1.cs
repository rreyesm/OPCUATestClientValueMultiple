using Opc.Ua;
using Opc.Ua.Client;
using System.Security.Cryptography.X509Certificates;
using OPCUATestClientValueMultiple.Classes;
using System.Windows.Forms;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;

namespace OPCUATestClientValueMultiple
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void btnConnection_Click(object sender, EventArgs e)
        {
            var endpointUrl = "opc.tcp://YOUR_IP:YOUR_PORT"; // Replace with OPC UA Server URL

            Opc.Ua.ApplicationConfiguration configuration = new Opc.Ua.ApplicationConfiguration();
            ClientConfiguration clientConfiguration = new ClientConfiguration();

            configuration.ClientConfiguration = clientConfiguration;
            configuration.ApplicationType = ApplicationType.Client;
            configuration.ApplicationName = "TestOPCUA";

            ISession? session = null;

            try
            {
                //We discover the client passing configuration and URL endpoint
                var discoveryClient = await DiscoveryClient.CreateAsync(configuration, new Uri(endpointUrl));
                EndpointDescriptionCollection endpoints = await discoveryClient.GetEndpointsAsync(null);

                EndpointDescription? selectedEndpoint = endpoints.FirstOrDefault();

                if (selectedEndpoint == null)
                {
                    throw new Exception("It's no possible to get anyone endpoint from server");
                }

                EndpointConfiguration endpointConfiguration = EndpointConfiguration.Create(configuration);
                ConfiguredEndpoint endpoint = new ConfiguredEndpoint(null, selectedEndpoint, endpointConfiguration);

                // Session options
                // Sets whether or not the discovery endpoint is used to update the endpoint description before connecting.
                bool updateBeforeConnect = false;

                // Sets whether or not the domain in the certificate must match the endpoint used
                bool checkDomain = false;

                // The name to assign to the session
                string sessionName = configuration.ApplicationName;

                // The session's timeout interval
                uint sessionTimeout = 60000;

                string password = "YOUR_PASSWORD";
                byte[] bytePasseword = Encoding.UTF8.GetBytes(password);

                // The identity of the user attempting to connect. This can be anonymous as is used here,
                // or can be specified by a variety of means, including username and password, certificate,
                // or token.
                var userIdentity = new UserIdentity("cservice", bytePasseword);

                // List of preferred locales
                List<string> preferredLocales = null;

                var securityConfiguration = new SecurityConfiguration
                {
                    ApplicationCertificate = new CertificateIdentifier
                    {
                        StoreType = "Directory",
                        StorePath = $@"CertificateStores\App",
                        SubjectName = "CN = OPCUATestClientValueMultiple"
                    },
                    TrustedIssuerCertificates = new CertificateTrustList
                    {
                        StoreType = "Directory",
                        StorePath = $@"CertificateStores\Trusted"
                    }
                };

                configuration.SecurityConfiguration = securityConfiguration;

                //// Certificate file path and private key
                string certPath = @"CertificateStores\Trusted\OPCUATest.crt";
                string certPassword = "YOUR_PASSWORD_CERTIFICATE";

                if (!File.Exists(@"CertificateStores\Trusted\OPCUATest.crt"))
                {
                    MessageBox.Show("El archivo no existe");
                    return;
                }

                // Cargar certificado y clave privada
                X509Certificate2 cert = new X509Certificate2(certPath, certPassword);
                configuration.SecurityConfiguration.ApplicationCertificate = new CertificateIdentifier(cert);
                X509Certificate2 clientCertificate = configuration.SecurityConfiguration.ApplicationCertificate.FindAsync().Result;

                configuration.CertificateValidator.AutoAcceptUntrustedCertificates = true; // If you set "true" value you can read without certificate

                // Crear telemetry context if this exists
                // Use the telemetry context configuration
                var serviceMessageContext = configuration.CreateMessageContext();
                ITelemetryContext? telemetryContext = serviceMessageContext?.Telemetry;

                // Create the session
                ISessionFactory sessionFactory = new DefaultSessionFactory(telemetryContext);

                session = sessionFactory.CreateAsync(configuration, endpoint, updateBeforeConnect, checkDomain, sessionName, sessionTimeout, userIdentity, preferredLocales).Result;

                // OPTION 1: GET VALUES FROM NODES VALUES ARRAY 
                NodeId nodeId = new NodeId("ns=2;s=MACHINE R_Frame.OPC_Drives_db._000.MainDrive.Meter.Absolut.X"); //ns=4;i=3
                var value = session.ReadValueAsync(nodeId);

                //// Read one variable OPC UA
                var nodeToRead = new ReadValueId
                {
                    NodeId = new NodeId("ns=2;s=MACHINE R_Frame.OPC_Drives_db._000.MainDrive.Meter.Absolut.X"), // Reemplaza con el NodeId de la variable que deseas leer
                    AttributeId = Attributes.Value
                };
                var nodeSpeed = new ReadValueId
                {
                    NodeId = new NodeId("ns=2;s=MACHINE R_Frame.OPC_Drives_db._000.MainDrive.Speed.X"),
                    AttributeId = Attributes.Value
                };

                // Set all values to read
                var nodesToRead = new[] { nodeToRead, nodeSpeed };
                var readResults = await session.ReadAsync(null, 0, TimestampsToReturn.Both, nodesToRead, CancellationToken.None);

                // Get more values
                var dataValueCollection = readResults.Results.ToList();
                dgvVariables.DataSource = dataValueCollection;

                //// Write an OPC UA variable
                //var nodeToWrite = new WriteValue
                //{
                //    NodeId = new NodeId("ns=2;s=MyVariable"), // Replace with the NodeId the variable that you want to write
                //    AttributeId = Attributes.Value,
                //    Value = new DataValue(new Variant(123)) // Replace with value that you want to write
                //};
                //var nodesToWrite = new[] { nodeToWrite };
                //var writeResults = session.Write(null, nodesToWrite).Result;

                // OPTION 2: GET VALUES FROM NODES VALUES ARRAY FROM A INITIAL LIST 
                List<string> variablesMachine = new List<string>()
                {
                    "ns = 2; s = MACHINE R_Schrink.OPC_Preselection_Temperature_Shrink.541.cooling roller.temperature.X",
                    "ns = 2; s = MACHINE R_Schrink.OPC_Preselection_Temperature_Shrink.541.cooling roller.temperature.WX",
                    "ns = 2; s = MACHINE R_Schrink.OPC_Preselection_Temperature_Shrink.541.cooling roller.temperature.Min",
                    "ns = 2; s = MACHINE R_Schrink.OPC_Preselection_Temperature_Shrink.541.cooling roller.temperature.Max",
                    "ns = 2; s = MACHINE R_Schrink.OPC_Preselection_Temperature_Shrink.541.cooling roller.temperature.Err",

                    "ns=2; s = MACHINE R_Schrink.OPC_Preselection_Temperature_Shrink.535.Calender.temperature.X",
                    "ns = 2; s = MACHINE R_Schrink.OPC_Preselection_Temperature_Shrink.535.Calender.temperature.WX",
                    "ns = 2; s = MACHINE R_Schrink.OPC_Preselection_Temperature_Shrink.535.Calender.temperature.Min",
                    "ns = 2; s = MACHINE R_Schrink.OPC_Preselection_Temperature_Shrink.535.Calender.temperature.Max",
                    "ns = 2; s = MACHINE R_Schrink.OPC_Preselection_Temperature_Shrink.535.Calender.temperature.Err",

                    "ns=2; s = MACHINE R_Schrink.OPC_Preselection_Temperature_Shrink.515.rubber belt.temperature.X",
                    "ns = 2; s = MACHINE R_Schrink.OPC_Preselection_Temperature_Shrink.515.rubber belt.temperature.WX ",
                    "ns = 2; s = MACHINE R_Schrink.OPC_Preselection_Temperature_Shrink.515.rubber belt.temperature.Min",
                    "ns = 2; s = MACHINE R_Schrink.OPC_Preselection_Temperature_Shrink.515.rubber belt.temperature.Max",
                    "ns = 2; s = MACHINE R_Schrink.OPC_Preselection_Temperature_Shrink.515.rubber belt.temperature.Err",

                    "ns=2;s=MACHINE R_Schrink.OPC_Other_db_Mahlo.Mahlo_Optipac.OMT.Temperature.X",

                    "ns=2;s=MACHINE R_Frame.OPC_Other_db.Mahlo_Optipac.OMT.Temperature.X",

                    "ns=2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone_Heatingroller_185.Temperature.X",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone_Heatingroller_185.Temperature.WX",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone_Heatingroller_185.Temperature.Min",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone_Heatingroller_185.Temperature.Max",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone_Heatingroller_185.Temperature.Err",

                    "ns=2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone_Heatingroller_135.Temperature.X",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone_Heatingroller_135.Temperature.WX",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone_Heatingroller_135.Temperature.Min",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone_Heatingroller_135.Temperature.Max",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone_Heatingroller_135.Temperature.Err",

                    "ns=2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone08_Right.Temperature.X",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone08_Right.Temperature.WX",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone08_Right.Temperature.Min",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone08_Right.Temperature.Max",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone08_Right.Temperature.Err",

                    "ns=2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone08_Left.Temperature.X",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone08_Left.Temperature.WX",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone08_Left.Temperature.Min",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone08_Left.Temperature.Max",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone08_Left.Temperature.Err",

                    "ns=2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone07_Right.Temperature.X",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone07_Right.Temperature.WX",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone07_Right.Temperature.Min",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone07_Right.Temperature.Max",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone07_Right.Temperature.Err",

                    "ns=2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone07_Left.Temperature.X",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone07_Left.Temperature.WX",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone07_Left.Temperature.Min",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone07_Left.Temperature.Max",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone07_Left.Temperature.Err",

                    "ns=2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone06_Right.Temperature.X",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone06_Right.Temperature.WX",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone06_Right.Temperature.Min",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone06_Right.Temperature.Max",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone06_Right.Temperature.Err",

                    "ns=2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone06_Left.Temperature.X",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone06_Left.Temperature.WX",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone06_Left.Temperature.Min",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone06_Left.Temperature.Max",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone06_Left.Temperature.Err",

                    "ns=2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone05_Right.Temperature.X",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone05_Right.Temperature.WX",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone05_Right.Temperature.Min",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone05_Right.Temperature.Max",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone05_Right.Temperature.Err",

                    "ns=2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone05_Left.Temperature.X",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone05_Left.Temperature.WX",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone05_Left.Temperature.Min",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone05_Left.Temperature.Max",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone05_Left.Temperature.Err",

                    "ns=2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone04_Right.Temperature.X",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone04_Right.Temperature.WX",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone04_Right.Temperature.Min",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone04_Right.Temperature.Max",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone04_Right.Temperature.Err",

                    "ns=2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone04_Left.Temperature.X",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone04_Left.Temperature.WX",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone04_Left.Temperature.Min",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone04_Left.Temperature.Max",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone04_Left.Temperature.Err",

                    "ns=2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone03_Right.Temperature.X",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone03_Right.Temperature.WX",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone03_Right.Temperature.Min",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone03_Right.Temperature.Max",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone03_Right.Temperature.Err",

                    "ns=2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone03_Left.Temperature.X",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone03_Left.Temperature.WX",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone03_Left.Temperature.Min",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone03_Left.Temperature.Max",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone03_Left.Temperature.Err",

                    "ns=2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone02_Right.Temperature.X",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone02_Right.Temperature.WX",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone02_Right.Temperature.Min",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone02_Right.Temperature.Max",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone02_Right.Temperature.Err",

                    "ns=2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone02_Left.Temperature.X",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone02_Left.Temperature.WX",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone02_Left.Temperature.Min",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone02_Left.Temperature.Max",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone02_Left.Temperature.Err",

                    "ns=2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone01_Right.Temperature.X",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone01_Right.Temperature.WX",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone01_Right.Temperature.Min",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone01_Right.Temperature.Max",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone01_Right.Temperature.Err",

                    "ns=2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone01_Left.Temperature.X",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone01_Left.Temperature.WX",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone01_Left.Temperature.Min",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone01_Left.Temperature.Max",
                    "ns = 2; s = MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Zone01_Left.Temperature.Err",

                    "ns=2;s=MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Mode.Auto.X",
                    "ns=2;s=MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Mode.Auto.WX",
                    "ns=2;s=MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Limit.Min",
                    "ns=2;s=MACHINE R_Frame.OPC_Heater_Temperaure_db.Heater.Limit.Max",

                };

                NodeList nodeList = new NodeList();
                nodeList.AddNodeListVariable(variablesMachine);

                ReadValueId[] nodesToRead2 = nodeList.GetNodeList().ToArray();

                //Get values from session
                var readResults2 = await session.ReadAsync(null, 0, TimestampsToReturn.Both, nodesToRead2, CancellationToken.None);

                List<DataValueExt> dataValueExts = nodeList.GetRelations(nodesToRead2, readResults2.Results);

                //// Get more values
                //var dataValueCollection2 = readResults2.Results.ToList();
                //dgvVariables.DataSource = dataValueCollection2;

                // Get only Variable, Value and StatusCode
                dgvVariables2.DataSource = dataValueExts;
            }
            catch (Exception ex)
            {
            }
            finally
            {
                if (session != null && session.Connected)
                {
                    await session.CloseAsync();
                    session.Dispose();
                }
            }
        }

    }

}