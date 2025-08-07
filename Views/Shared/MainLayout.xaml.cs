using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Shapes;
using Front_essetrack.Views;
using Front_essetrack.Properties;
using System.ComponentModel;
using Front_essetrack.Services;
using System.Windows.Media.Imaging;
using System.Linq;
using Front_essetrack.Models;
using Front_essetrack.Services;
using System.Diagnostics;

namespace Front_essetrack.Views.Shared
{
    /// <summary>
    /// Logique d'interaction pour MainLayout.xaml
    /// </summary>
    public partial class MainLayout : UserControl, INotifyPropertyChanged
    {
        private bool isDarkMode = false;
        private static bool _isOnline;
        private readonly UserService _userService;
        private bool _isManualToggle = false;

        public static bool IsOnline
        {
            get { return _isOnline; }
            set
            {
                if (_isOnline != value)
                {
                    _isOnline = value;
                    OnIsOnlineChanged();
                }
            }
        }

        private static event System.EventHandler IsOnlineChanged;

        private static void OnIsOnlineChanged()
        {
            IsOnlineChanged?.Invoke(null, System.EventArgs.Empty);
        }

        private MainWindow _mainWindow;

        public MainLayout()
        {
            InitializeComponent();
            _mainWindow = Application.Current.MainWindow as MainWindow;
            _userService = UserService.Instance;
            LoadSavedState();
            OnlineToggle.IsChecked = IsOnline;
            UpdateUserInfo();
            UpdateUserName();
            LoadUserAvatar();
            IsOnlineChanged += MainLayout_IsOnlineChanged;

            // Set up notification popup events
            NotificationsPopupControl.SeeAllClicked += NotificationsPopupControl_SeeAllClicked;
            NotificationsPopupControl.SeeMoreClicked += NotificationsPopupControl_SeeMoreClicked;

            // Initialize notification badge
            UpdateNotificationBadge();

            InitializeNetworkMonitoring();
        }

        private void MainLayout_IsOnlineChanged(object sender, System.EventArgs e)
        {
            // Mettre à jour l'interface en fonction du mode
            if (OnlineText != null)
            {
                OnlineText.Text = IsOnline ? "Online" : "Offline";
            }
            if (HelloText != null)
            {
                UpdateUserInfo();
            }
        }

        private void LoadSavedState()
        {
            // Charger l'état sauvegardé
            IsOnline = Settings.Default.IsOnline;
            OnlineToggle.IsChecked = IsOnline;
            UpdateOnlineStatus(IsOnline);

            if (Settings.Default.IsDarkMode)
            {
                isDarkMode = true;
                ApplyTheme();
            }
        }

        private void UpdateUserInfo()
        {

            var userService = UserService.Instance;
            if (userService != null)
            {
                var currentUser = userService.GetCurrentUser();

                if (currentUser != null && HelloText != null)
                {
                    HelloText.Text = $"Hello {currentUser.FirstName}";
                    CompanyText.Text = Properties.Settings.Default.Title;
                }
            }
        }

        public void NavigateTo(Page page)
        {
            ContentArea.Navigate(page);
        }

        private void Dashboard_Click(object sender, RoutedEventArgs e)
        {
            // Debug.WriteLine($"Dashboard navigation triggered. Online status: {IsOnline}");
            // try
            // {
            //     Page targetPage = IsOnline ? new DashboardPage() : new DashboardPageOffline();
            //     Debug.WriteLine($"Navigating to: {targetPage.GetType().Name}");
            //     ContentArea.Navigate(targetPage);
            //     Debug.WriteLine("Navigation completed successfully");
            // }
            // catch (Exception ex)
            // {
            //     Debug.WriteLine($"Error navigating to dashboard: {ex.Message}");
            //     MessageBox.Show($"Error loading dashboard: {ex.Message}", "Navigation Error", 
            //                    MessageBoxButton.OK, MessageBoxImage.Error);
            // }
            // if(IsOnline)
            // {
                ContentArea.Navigate(new DashboardPage());
            // }
            // else
            // {
            //     ContentArea.Navigate(new DashboardPageOffline());
            // }
        }

        private void Jobs_Click(object sender, RoutedEventArgs e)
        {
            ContentArea.Navigate( new JobsPage());
        }

        private void AssignedJobs_Click(object sender, RoutedEventArgs e)
        {
            ContentArea.Navigate(new AssignedJobsPage() );
        }

        private void Clients_Click(object sender, RoutedEventArgs e)
        {
            ContentArea.Navigate( new ClientPage());
        }

        private void Districts_Click(object sender, RoutedEventArgs e)
        {
            ContentArea.Navigate( new DistrictsPage() );
        }

        private void Areas_Click(object sender, RoutedEventArgs e)
        {
            ContentArea.Navigate( new AreaPage() );
        }

        private void Surfaces_Click(object sender, RoutedEventArgs e)
        {
            ContentArea.Navigate( new SurfacesPage() );
        }

        private void Assets_Click(object sender, RoutedEventArgs e)
        {
            ContentArea.Navigate( new AssetsPage() );
        }

        private void AssetTypes_Click(object sender, RoutedEventArgs e)
        {
            ContentArea.Navigate( new AssetsTypePage());
        }

        private void NCR_Click(object sender, RoutedEventArgs e)
        {
            ContentArea.Navigate( new NcrPage());
        }

        private void PendingSyncAssets_Click(object sender, RoutedEventArgs e)
        {
            ContentArea.Navigate(new PendingSyncAssets());

        }
        private void PendingSyncDistricts_Click(object sender, RoutedEventArgs e)
        {
            ContentArea.Navigate(new PendingSyncDisctricts());
        }
        private void PendingSyncAreas_Click(object sender, RoutedEventArgs e)
        {
            ContentArea.Navigate(new PendingSyncAreas());
        }
        private void PendingSyncSurfaces_Click(object sender, RoutedEventArgs e)
        {
            ContentArea.Navigate(new PendingSyncSurfaces());
        }

        private void SubmittedReports_Click(object sender, RoutedEventArgs e)
        {
            ContentArea.Navigate(new Readforeview());
        }

        private void RejectedReports_Click(object sender, RoutedEventArgs e)
        {
            ContentArea.Navigate(new Rejected());
        }

        private void CompletedReports_Click(object sender, RoutedEventArgs e)
        {
            ContentArea.Navigate(new Completed());
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            // Reset user settings
            Settings.Default.IsOnline = false;
            Settings.Default.Save();

            // Navigate to login page
            if (_mainWindow?.MainFrame != null)
            {
                _mainWindow.MainFrame.Navigate(new LoginPage());
            }
        }

        private void ToggleJobsMenu(object sender, RoutedEventArgs e)
        {
            JobsSubMenu.Visibility = JobsSubMenu.Visibility == Visibility.Visible ?
                Visibility.Collapsed : Visibility.Visible;
            RotateArrow(JobsToggle, JobsSubMenu.Visibility == Visibility.Visible);
        }

        private void ToggleAssetsMenu(object sender, RoutedEventArgs e)
        {
            AssetsSubMenu.Visibility = AssetsSubMenu.Visibility == Visibility.Visible ?
                Visibility.Collapsed : Visibility.Visible;
            RotateArrow(AssetsToggle, AssetsSubMenu.Visibility == Visibility.Visible);
        }

        private void ToggleReportsMenu(object sender, RoutedEventArgs e)
        {
            ReportsSubMenu.Visibility = ReportsSubMenu.Visibility == Visibility.Visible ?
                Visibility.Collapsed : Visibility.Visible;
            RotateArrow(ReportsToggle, ReportsSubMenu.Visibility == Visibility.Visible);
        }

        private void ToggleSyncMenu(object sender, RoutedEventArgs e)
        {
            SyncSubMenu.Visibility = SyncSubMenu.Visibility == Visibility.Visible ?
                Visibility.Collapsed : Visibility.Visible;
            RotateArrow(SyncToggle, SyncSubMenu.Visibility == Visibility.Visible);
        }

        private void ToggleOnlineStatus(object sender, RoutedEventArgs e)
        {
            _isManualToggle = true;
            bool isOnline = OnlineToggle.IsChecked ?? false;
            UpdateStatusText(isOnline);
            
            // Ici, vous pouvez ajouter la logique pour gérer le mode hors ligne/en ligne
            if (isOnline)
            {
                // Mode en ligne
                MessageBox.Show("Application en mode en ligne", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                StartSynchronization();
            }
            else
            {
                // Mode hors ligne
                MessageBox.Show("Application en mode hors ligne", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            
            _isManualToggle = false;
        }

        public event EventHandler<bool> OnlineStatusChanged;


private async void StartSynchronization()
{
    try
    {
        var syncService = new SyncService();

await syncService.SyncEntityAsync<Front_essetrack.Models.Asset>("sync_asset.php");
await syncService.SyncEntityAsync<Front_essetrack.Models.Client>("sync_client.php");
await syncService.SyncEntityAsync<Front_essetrack.Models.Job>("sync_job.php");
await syncService.SyncEntityAsync<Front_essetrack.Models.District>("sync_district.php");
await syncService.SyncEntityAsync<Front_essetrack.Models.Area>("sync_area.php");
await syncService.SyncEntityAsync<Front_essetrack.Models.Surface>("sync_surface.php");


        MessageBox.Show("Données synchronisées avec succès.", "Synchronisation", MessageBoxButton.OK, MessageBoxImage.Information);
    }
    catch (Exception ex)
    {
        MessageBox.Show($"Erreur de synchronisation: {ex.Message}");
    }
}

        private void UpdateOnlineStatus(bool isOnline)
        {
            IsOnline = isOnline;
            OnlineToggle.IsChecked = isOnline;

            OnlineText.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(
                isOnline ? "#22C55E" : "#94A3B8"));
            OfflineText.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(
                !isOnline ? "#22C55E" : "#94A3B8"));

            // Mettre à jour l'icône du nuage
            if (CloudIconStatus != null)
            {
                CloudIconStatus.Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString(
                    isOnline ? "#22C55E" : "#EF4444"));
            }

            OnlineStatusChanged?.Invoke(this, isOnline);
            SaveState();
        }

        private void ToggleTheme(object sender, RoutedEventArgs e)
        {
            isDarkMode = !isDarkMode;
            ApplyTheme();
            SaveState();
        }

        private void ApplyTheme()
        {
            var app = Application.Current;
            var dicts = app.Resources.MergedDictionaries;
            // Supprimer l'ancien dictionnaire de couleurs
            var oldDict = dicts.FirstOrDefault(d => d.Source != null && (d.Source.OriginalString.Contains("ColorsLight.xaml") || d.Source.OriginalString.Contains("ColorsDark.xaml")));
            if (oldDict != null)
                dicts.Remove(oldDict);
            // Ajouter le bon dictionnaire
            var newDict = new ResourceDictionary();
            if (isDarkMode)
                newDict.Source = new Uri("/Front_essetrack;component/Resources/ColorsDark.xaml", UriKind.Relative);
            else
                newDict.Source = new Uri("/Front_essetrack;component/Resources/ColorsLight.xaml", UriKind.Relative);
            dicts.Add(newDict);
        }

        private void SaveState()
        {
            Settings.Default.IsOnline = IsOnline;
            Settings.Default.IsDarkMode = isDarkMode;
            Settings.Default.Save();
        }

        public static bool GetOnlineStatus()
        {
            return Settings.Default.IsOnline;
        }

        private void RotateArrow(TextBlock toggle, bool isExpanded)
        {
            toggle.Text = isExpanded ? "-" : "+";
        }

        private void Profile_Click(object sender, RoutedEventArgs e)
        {
            ContentArea.Navigate(new ProfilePage());
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public void UpdateUserName()
        {
            var userService = UserService.Instance;
            if (userService != null)
            {
                var currentUser = userService.GetCurrentUser();
                if (currentUser != null && HelloText != null)
                {
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        HelloText.Text = $"Hello {currentUser.FirstName}";
                    });
                }
            }
        }

        private void LoadUserAvatar()
        {
            try
            {
                var currentUser = _userService?.GetCurrentUser();
                string avatarPath = currentUser?.AvatarPath;

                if (string.IsNullOrEmpty(avatarPath))
                {
                    avatarPath = "/Front_essetrack;component/Assets/Avatar_homme.png";
                }

                var navbarAvatar = this.FindName("NavbarAvatar") as Image;
                if (navbarAvatar != null)
                {
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    if (avatarPath.StartsWith("/Front_essetrack;component/"))
                    {
                        bitmap.UriSource = new Uri(avatarPath, UriKind.Relative);
                    }
                    else if (avatarPath.StartsWith("/"))
                    {
                        bitmap.UriSource = new Uri($"/Front_essetrack;component{avatarPath}", UriKind.Relative);
                    }
                    else
                    {
                        bitmap.UriSource = new Uri(avatarPath, UriKind.Absolute);
                    }
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    bitmap.Freeze();

                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        navbarAvatar.Source = bitmap;
                    });
                }
                else
                {
                    Console.WriteLine("NavbarAvatar est null");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors du chargement de l'avatar : {ex.Message}");

                // En cas d'erreur, charger l'avatar par défaut
                var navbarAvatar = this.FindName("NavbarAvatar") as Image;
                if (navbarAvatar != null)
                {
                    BitmapImage defaultBitmap = new BitmapImage();
                    defaultBitmap.BeginInit();
                    defaultBitmap.UriSource = new Uri("/Front_essetrack;component/Assets/Avatar_homme.png", UriKind.Relative);
                    defaultBitmap.CacheOption = BitmapCacheOption.OnLoad;
                    defaultBitmap.EndInit();
                    defaultBitmap.Freeze();

                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        navbarAvatar.Source = defaultBitmap;
                    });
                }
            }
        }

        public void UpdateUserAvatar(string avatarPath)
        {
            try
            {
                if (string.IsNullOrEmpty(avatarPath))
                {
                    avatarPath = "pack://application:,,,/Front_essetrack;component/Assets/Avatar_homme.png";
                }
                else if (!avatarPath.StartsWith("pack://"))
                {
                    avatarPath = $"pack://application:,,,{avatarPath}";
                }

                var navbarAvatar = this.FindName("NavbarAvatar") as Image;
                if (navbarAvatar != null)
                {
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(avatarPath);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    bitmap.Freeze();

                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        navbarAvatar.Source = bitmap;
                        Console.WriteLine($"Avatar mis à jour dans la navbar avec le chemin : {avatarPath}");
                    });

                    // Mettre à jour l'avatar dans le service utilisateur
                    var currentUser = _userService?.GetCurrentUser();
                    if (currentUser != null)
                    {
                        currentUser.AvatarPath = avatarPath;
                        _userService.UpdateUser(currentUser);
                        Console.WriteLine($"Avatar mis à jour dans le service utilisateur avec le chemin : {avatarPath}");
                    }
                }
                else
                {
                    Console.WriteLine("NavbarAvatar est null");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la mise à jour de l'avatar : {ex.Message}");

                // En cas d'erreur, charger l'avatar par défaut
                var navbarAvatar = this.FindName("NavbarAvatar") as Image;
                if (navbarAvatar != null)
                {
                    BitmapImage defaultBitmap = new BitmapImage();
                    defaultBitmap.BeginInit();
                    defaultBitmap.UriSource = new Uri("pack://application:,,,/Front_essetrack;component/Assets/Avatar_homme.png");
                    defaultBitmap.CacheOption = BitmapCacheOption.OnLoad;
                    defaultBitmap.EndInit();
                    defaultBitmap.Freeze();

                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        navbarAvatar.Source = defaultBitmap;
                        Console.WriteLine("Avatar par défaut chargé dans la navbar");
                    });
                }
            }
        }

        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            SettingsPopup.IsOpen = !SettingsPopup.IsOpen;
        }

        private void CheckForUpdates_Click(object sender, RoutedEventArgs e)
        {
            // Fermer le popup des paramètres
            SettingsPopup.IsOpen = false;

            // Afficher un message informant l'utilisateur que l'application est à jour
            MessageBox.Show("Your application is up to date!", "Updates", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ToggleNotifications(object sender, RoutedEventArgs e)
        {
            // Toggle the notification popup visibility
            NotificationsPopup.IsOpen = !NotificationsPopup.IsOpen;

            // If opening the popup, update the unread count
            if (NotificationsPopup.IsOpen)
            {
                UpdateNotificationBadge();
            }
        }

        private void UpdateNotificationBadge()
        {
            // Get the count of unread notifications
            int unreadCount = NotificationsPopupControl.UnreadNotifications.Count;

            // Update the badge text
            var badgeText = (TextBlock)NotificationBadge.Child;
            badgeText.Text = unreadCount.ToString();

            // Show/hide the badge based on whether there are unread notifications
            NotificationBadge.Visibility = unreadCount > 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void NotificationsPopupControl_SeeAllClicked(object sender, EventArgs e)
        {
            // Close the popup
            NotificationsPopup.IsOpen = false;

            // Here you would navigate to a full notifications page
            // For now, we'll just mark all as read
            NotificationsPopupControl.MarkAllAsRead();
            UpdateNotificationBadge();
        }

        private void NotificationsPopupControl_SeeMoreClicked(object sender, EventArgs e)
        {
            // Close the popup
            NotificationsPopup.IsOpen = false;

            // Here you would navigate to a page showing older notifications
            // For now, we'll just mark all as read
            NotificationsPopupControl.MarkAllAsRead();
            UpdateNotificationBadge();
        }

        private void InitializeNetworkMonitoring()
        {
            // Initialiser l'état du toggle en fonction de la connexion Internet
            UpdateOnlineStatus(NetworkService.Instance.IsConnectedToInternet());

            // S'abonner aux changements de connexion
            NetworkService.Instance.ConnectionStatusChanged += (sender, isConnected) =>
            {
                if (!_isManualToggle)
                {
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        UpdateOnlineStatus(isConnected);
                    });
                }
            };
        }

        private void UpdateStatusText(bool isOnline)
        {
            if (isOnline)
            {
                OnlineText.Foreground = System.Windows.Media.Brushes.Green;
                OfflineText.Foreground = System.Windows.Media.Brushes.Gray;
            }
            else
            {
                OnlineText.Foreground = System.Windows.Media.Brushes.Gray;
                OfflineText.Foreground = System.Windows.Media.Brushes.Red;
            }
        }
    }
}


