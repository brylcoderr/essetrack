using System;
using System.Net.NetworkInformation;
using System.Windows;

namespace Front_essetrack.Services
{
    public class NetworkService
    {
        private static NetworkService _instance;
        public static NetworkService Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new NetworkService();
                return _instance;
            }
        }

        public event EventHandler<bool> ConnectionStatusChanged;

        // Simple flag to control if network is allowed
        public static bool IsNetworkEnabled { get; set; } = true;

        private NetworkService()
        {
            NetworkChange.NetworkAvailabilityChanged += NetworkChange_NetworkAvailabilityChanged;
        }

        private void NetworkChange_NetworkAvailabilityChanged(object sender, NetworkAvailabilityEventArgs e)
        {
            ConnectionStatusChanged?.Invoke(this, e.IsAvailable);
        }

        public bool IsConnectedToInternet()
        {
            // If network is disabled by toggle, always return false
            if (!IsNetworkEnabled)
                return false;

            try
            {
                using (var ping = new Ping())
                {
                    var reply = ping.Send("8.8.8.8", 2000);
                    return reply?.Status == IPStatus.Success;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}