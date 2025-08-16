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
            
            // Set data context for binding
            this.DataContext = this;
            
            // Default to showing all notifications
            NotificationsItemsControl.ItemsSource = Notifications;
        }

        // UPDATED method to handle different types of items
        public void AddSyncNotification(string itemTitle, string itemLocation, bool isSuccess, string itemType = "NCR")
        {
            string message;
            string avatarSource;
            string timeAgo = "Just now";
            
            // Format location text based on item type
            string locationText = "";
            if (itemType.Equals("NCR", StringComparison.OrdinalIgnoreCase))
            {
                locationText = $"for asset '{itemLocation}'";
            }
            else if (itemType.Equals("Surface", StringComparison.OrdinalIgnoreCase))
            {
                locationText = $"in area '{itemLocation}'";
            }
            else if (itemType.Equals("Area", StringComparison.OrdinalIgnoreCase))
            {
                locationText = $"in district '{itemLocation}'";
            }
            else if (itemType.Equals("District", StringComparison.OrdinalIgnoreCase))
            {
                locationText = $"for client '{itemLocation}'";
            }
            else if (itemType.Equals("Asset", StringComparison.OrdinalIgnoreCase))
            {
                locationText = !string.IsNullOrEmpty(itemLocation) ? $"(ID: {itemLocation})" : "";
            }
            
            if (isSuccess)
            {
                message = $"{itemType} '{itemTitle}' {locationText} synced successfully ✓";
                avatarSource = "pack://application:,,,/Front_essetrack;component/Assets/success.png";
            }
            else
            {
                message = $"Failed to sync {itemType} '{itemTitle}' {locationText} ✗";
                avatarSource = "/Front_essetrack;component/Assets/failed.png";
            }
            
            var notification = new NotificationItem(
                isSuccess ? "Sync Success" : "Sync Failed",
                message,
                timeAgo,
                avatarSource,
                false // Mark as unread
            );
            
            // Add to the beginning of the list so it appears at the top
            Notifications.Insert(0, notification);
            
            if (!notification.IsRead)
            {
                UnreadNotifications.Insert(0, notification);
            }
            
            // Limit notifications to prevent memory issues (keep last 50)
            while (Notifications.Count > 50)
            {
                var lastItem = Notifications[Notifications.Count - 1];
                Notifications.RemoveAt(Notifications.Count - 1);
                
                if (UnreadNotifications.Contains(lastItem))
                {
                    UnreadNotifications.Remove(lastItem);
                }
            }
        }

        
        public void AddBatchSyncNotification(int successCount, int totalCount, string itemType = "NCRs")
        {
            string message;
            string avatarSource;
            string timeAgo = "Just now";
            bool isSuccess = successCount == totalCount;
            
            if (isSuccess)
            {
                message = $"All {totalCount} {itemType} synced successfully! ✓";
                avatarSource = "pack://application:,,,/Front_essetrack;component/Assets/success.png";
            }
            else if (successCount > 0)
            {
                message = $"Partial sync: {successCount}/{totalCount} {itemType} synced successfully";
                avatarSource = "pack://application:,,,/Front_essetrack;component/Assets/success.png";
            }
            else
            {
                message = $"Failed to sync all {totalCount} {itemType} ✗";
                avatarSource = "/Front_essetrack;component/Assets/failed.png";
            }
            
            var notification = new NotificationItem(
                "Batch Sync",
                message,
                timeAgo,
                avatarSource,
                false
            );
            
            Notifications.Insert(0, notification);
            UnreadNotifications.Insert(0, notification);
        }

        // Clear all sync notifications
        public void ClearSyncNotifications()
        {
            for (int i = Notifications.Count - 1; i >= 0; i--)
            {
                if (Notifications[i].UserName.Contains("Sync"))
                {
                    var item = Notifications[i];
                    Notifications.RemoveAt(i);
                    if (UnreadNotifications.Contains(item))
                    {
                        UnreadNotifications.Remove(item);
                    }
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