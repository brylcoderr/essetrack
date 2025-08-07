using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace Front_essetrack.Views.Shared
{
    public partial class NotificationsPopup : UserControl
    {
        public ObservableCollection<NotificationItem> Notifications { get; private set; }
        public ObservableCollection<NotificationItem> UnreadNotifications { get; private set; }

        public event EventHandler SeeAllClicked;
        public event EventHandler SeeMoreClicked;

        public NotificationsPopup()
        {
            InitializeComponent();
            Notifications = new ObservableCollection<NotificationItem>();
            UnreadNotifications = new ObservableCollection<NotificationItem>();
            
            // Add sample notifications for demonstration
            LoadSampleNotifications();
            
            // Set data context for binding
            this.DataContext = this;
            
            // Default to showing all notifications
            NotificationsItemsControl.ItemsSource = Notifications;
        }

        private void LoadSampleNotifications()
        {
            // Sample avatars
            string avatarMale = "/Front_essetrack;component/Assets/Avatar_homme.png";
            string avatarFemale = "/Front_essetrack;component/Assets/Avatar_femme.png";
            
            // Add some sample notifications
            Notifications.Add(new NotificationItem("Geoffrey", "Lorem ipsum dolor sit amet", "7m", avatarMale, false));
            Notifications.Add(new NotificationItem("Lonnie", "Lorem ipsum dolor sit amet", "4h", avatarMale, true));
            Notifications.Add(new NotificationItem("Laurence", "Lorem ipsum dolor sit amet", "2h", avatarFemale, false));
            Notifications.Add(new NotificationItem("Jesse", "Lorem ipsum dolor sit amet", "9h", avatarMale, true));
            Notifications.Add(new NotificationItem("George", "Lorem ipsum dolor sit amet", "7m", avatarMale, false));
            Notifications.Add(new NotificationItem("Violet", "Lorem ipsum dolor sit amet", "7m", avatarFemale, true));

            // Add unread notifications
            foreach (var notification in Notifications)
            {
                if (!notification.IsRead)
                {
                    UnreadNotifications.Add(notification);
                }
            }
        }

        private void AllTab_Click(object sender, RoutedEventArgs e)
        {
            // Show all notifications
            NotificationsItemsControl.ItemsSource = Notifications;
            
            // Update tab styling
            AllTabButton.Foreground = new System.Windows.Media.SolidColorBrush(
                (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#3B82F6"));
            AllTabButton.FontWeight = FontWeights.SemiBold;
            
            UnreadTabButton.Foreground = new System.Windows.Media.SolidColorBrush(
                (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#64748B"));
            UnreadTabButton.FontWeight = FontWeights.Normal;
        }

        private void UnreadTab_Click(object sender, RoutedEventArgs e)
        {
            // Show only unread notifications
            NotificationsItemsControl.ItemsSource = UnreadNotifications;
            
            // Update tab styling
            UnreadTabButton.Foreground = new System.Windows.Media.SolidColorBrush(
                (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#3B82F6"));
            UnreadTabButton.FontWeight = FontWeights.SemiBold;
            
            AllTabButton.Foreground = new System.Windows.Media.SolidColorBrush(
                (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#64748B"));
            AllTabButton.FontWeight = FontWeights.Normal;
        }

        private void SeeAll_Click(object sender, RoutedEventArgs e)
        {
            SeeAllClicked?.Invoke(this, EventArgs.Empty);
        }

        private void SeeMoreNotifications_Click(object sender, RoutedEventArgs e)
        {
            SeeMoreClicked?.Invoke(this, EventArgs.Empty);
        }

        public void AddNotification(NotificationItem notification)
        {
            Notifications.Add(notification);
            
            if (!notification.IsRead)
            {
                UnreadNotifications.Add(notification);
            }
        }
        
        public void MarkAllAsRead()
        {
            foreach (var notification in Notifications)
            {
                notification.IsRead = true;
            }
            
            UnreadNotifications.Clear();
        }
    }

    public class NotificationItem
    {
        public string UserName { get; set; }
        public string Message { get; set; }
        public string TimeAgo { get; set; }
        public string AvatarSource { get; set; }
        public bool IsRead { get; set; }

        public NotificationItem(string userName, string message, string timeAgo, string avatarSource, bool isRead)
        {
            UserName = userName;
            Message = message;
            TimeAgo = timeAgo;
            AvatarSource = avatarSource;
            IsRead = isRead;
        }
    }
} 