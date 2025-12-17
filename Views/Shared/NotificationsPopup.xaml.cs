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

        // UPDATED method to handle different types of items including Areas with better formatting
        public void AddSyncNotification(string itemTitle, string itemLocation, bool isSuccess, string itemType = "NCR")
        {
            string message;
            string avatarSource;
            string timeAgo = "Just now";
            string notificationTitle;
            
            // Format location text based on item type
            string locationText = "";
            if (itemType.Equals("NCR", StringComparison.OrdinalIgnoreCase))
            {
                locationText = $"for asset '{itemLocation}'";
                notificationTitle = isSuccess ? "NCR Sync Success" : "NCR Sync Failed";
            }
            else if (itemType.Equals("Surface", StringComparison.OrdinalIgnoreCase))
            {
                locationText = $"in area '{itemLocation}'";
                notificationTitle = isSuccess ? "Surface Sync Success" : "Surface Sync Failed";
            }
            else if (itemType.Equals("Area", StringComparison.OrdinalIgnoreCase))
            {
                locationText = !string.IsNullOrEmpty(itemLocation) && itemLocation != "Unknown District" 
                    ? $"in district '{itemLocation}'" 
                    : "";
                notificationTitle = isSuccess ? "Area Sync Success" : "Area Sync Failed";
            }
            else if (itemType.Equals("District", StringComparison.OrdinalIgnoreCase))
            {
                locationText = !string.IsNullOrEmpty(itemLocation) && itemLocation != "Unknown Client" 
                    ? $"for client '{itemLocation}'" 
                    : "";
                notificationTitle = isSuccess ? "District Sync Success" : "District Sync Failed";
            }
            else if (itemType.Equals("Asset", StringComparison.OrdinalIgnoreCase))
            {
                locationText = !string.IsNullOrEmpty(itemLocation) && itemLocation != "Unknown Client" 
                    ? $"from client '{itemLocation}'" 
                    : "";
                notificationTitle = isSuccess ? "Asset Sync Success" : "Asset Sync Failed";
            }
            else
            {
                notificationTitle = isSuccess ? "Sync Success" : "Sync Failed";
            }
            
            if (isSuccess)
            {
                message = $"{itemType} '{itemTitle}' {locationText} synced successfully ✓";
                avatarSource = "pack://application:,,,/Front_essetrack;component/Assets/success.png";
            }
            else
            {
                message = $"Failed to sync {itemType} '{itemTitle}' {locationText} ✗";
                avatarSource = "pack://application:,,,/Front_essetrack;component/Assets/failed.png";
            }
            
            var notification = new NotificationItem(
                notificationTitle,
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

        // ADD: Specialized method for Area sync notifications with enhanced details
        public void AddAreaSyncNotification(string areaTitle, string districtTitle, bool isSuccess, string additionalInfo = "")
        {
            string message;
            string avatarSource;
            string timeAgo = "Just now";
            
            // Create enhanced message for areas
            string districtInfo = !string.IsNullOrEmpty(districtTitle) && districtTitle != "Unknown District" 
                ? $" in district '{districtTitle}'" 
                : "";
            
            string extraInfo = !string.IsNullOrEmpty(additionalInfo) ? $" - {additionalInfo}" : "";
            
            if (isSuccess)
            {
                message = $"Area '{areaTitle}'{districtInfo} synced successfully ✓{extraInfo}";
                avatarSource = "pack://application:,,,/Front_essetrack;component/Assets/success.png";
            }
            else
            {
                message = $"Failed to sync Area '{areaTitle}'{districtInfo} ✗{extraInfo}";
                avatarSource = "pack://application:,,,/Front_essetrack;component/Assets/failed.png";
            }
            
            var notification = new NotificationItem(
                isSuccess ? "Area Sync Success" : "Area Sync Failed",
                message,
                timeAgo,
                avatarSource,
                false
            );
            
            Notifications.Insert(0, notification);
            UnreadNotifications.Insert(0, notification);
            
            // Limit notifications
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

        // UPDATED method to handle different item types for batch notifications with better titles
        public void AddBatchSyncNotification(int successCount, int totalCount, string itemType = "NCRs")
        {
            string message;
            string avatarSource;
            string timeAgo = "Just now";
            string notificationTitle;
            bool isSuccess = successCount == totalCount;
            
            // Ensure proper pluralization for different item types
            string pluralItemType = itemType;
            if (!itemType.EndsWith("s", StringComparison.OrdinalIgnoreCase))
            {
                if (itemType.Equals("Asset", StringComparison.OrdinalIgnoreCase))
                    pluralItemType = "assets";
                else if (itemType.Equals("Surface", StringComparison.OrdinalIgnoreCase))
                    pluralItemType = "surfaces";
                else if (itemType.Equals("Area", StringComparison.OrdinalIgnoreCase))
                    pluralItemType = "areas";
                else if (itemType.Equals("District", StringComparison.OrdinalIgnoreCase))
                    pluralItemType = "districts";
                else
                    pluralItemType = itemType + "s";
            }
            
            // Set appropriate notification title based on item type
            if (itemType.Equals("Area", StringComparison.OrdinalIgnoreCase))
                notificationTitle = "Area Batch Sync";
            else if (itemType.Equals("District", StringComparison.OrdinalIgnoreCase))
                notificationTitle = "District Batch Sync";
            else if (itemType.Equals("Asset", StringComparison.OrdinalIgnoreCase))
                notificationTitle = "Asset Batch Sync";
            else
                notificationTitle = "Batch Sync";
            
            if (isSuccess)
            {
                message = $"All {totalCount} {pluralItemType} synced successfully! ✓";
                avatarSource = "pack://application:,,,/Front_essetrack;component/Assets/success.png";
            }
            else if (successCount > 0)
            {
                message = $"Partial sync: {successCount}/{totalCount} {pluralItemType} synced successfully";
                avatarSource = "pack://application:,,,/Front_essetrack;component/Assets/success.png";
            }
            else
            {
                message = $"Failed to sync all {totalCount} {pluralItemType} ✗";
                avatarSource = "pack://application:,,,/Front_essetrack;component/Assets/failed.png";
            }
            
            var notification = new NotificationItem(
                notificationTitle,
                message,
                timeAgo,
                avatarSource,
                false
            );
            
            Notifications.Insert(0, notification);
            UnreadNotifications.Insert(0, notification);
        }

        // ADD: Method to add area removal notification
        public void AddAreaRemovalNotification(string areaTitle, string districtTitle)
        {
            string districtInfo = !string.IsNullOrEmpty(districtTitle) && districtTitle != "Unknown District" 
                ? $" from district '{districtTitle}'" 
                : "";
                
            var notification = new NotificationItem(
                "Area Removed",
                $"Area '{areaTitle}'{districtInfo} was removed from sync queue",
                "Just now",
                "pack://application:,,,/Front_essetrack;component/Assets/info.png",
                false
            );
            
            Notifications.Insert(0, notification);
            UnreadNotifications.Insert(0, notification);
        }

        // ADD: Method to add area sync error with detailed information
        public void AddAreaSyncErrorNotification(string areaTitle, string districtTitle, string errorMessage)
        {
            string districtInfo = !string.IsNullOrEmpty(districtTitle) && districtTitle != "Unknown District" 
                ? $" in district '{districtTitle}'" 
                : "";
                
            var notification = new NotificationItem(
                "Area Sync Error",
                $"Area '{areaTitle}'{districtInfo} sync failed: {errorMessage}",
                "Just now",
                "pack://application:,,,/Front_essetrack;component/Assets/failed.png",
                false
            );
            
            Notifications.Insert(0, notification);
            UnreadNotifications.Insert(0, notification);
        }

        // Add specialized method for Asset sync notifications with more detailed info
        public void AddAssetSyncNotification(string equipmentId, string clientName, string assetType, bool isSuccess)
        {
            string message;
            string avatarSource;
            string timeAgo = "Just now";
            
            // Create detailed message for assets
            string clientInfo = !string.IsNullOrEmpty(clientName) && clientName != "Unknown Client" 
                ? $" from client '{clientName}'" 
                : "";
            
            if (isSuccess)
            {
                message = $"Asset '{equipmentId}'{clientInfo} synced successfully ✓";
                avatarSource = "pack://application:,,,/Front_essetrack;component/Assets/success.png";
            }
            else
            {
                message = $"Failed to sync Asset '{equipmentId}'{clientInfo} ✗";
                avatarSource = "pack://application:,,,/Front_essetrack;component/Assets/failed.png";
            }
            
            var notification = new NotificationItem(
                isSuccess ? "Asset Sync Success" : "Asset Sync Failed",
                message,
                timeAgo,
                avatarSource,
                false
            );
            
            Notifications.Insert(0, notification);
            UnreadNotifications.Insert(0, notification);
            
            // Limit notifications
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

        // UPDATED: Clear sync notifications with better filtering
        public void ClearSyncNotifications()
        {
            for (int i = Notifications.Count - 1; i >= 0; i--)
            {
                var notification = Notifications[i];
                if (notification.UserName.Contains("Sync", StringComparison.OrdinalIgnoreCase) || 
                    notification.UserName.Contains("Batch", StringComparison.OrdinalIgnoreCase))
                {
                    Notifications.RemoveAt(i);
                    if (UnreadNotifications.Contains(notification))
                    {
                        UnreadNotifications.Remove(notification);
                    }
                }
            }
        }

        // ADD: Clear only area-related notifications
        public void ClearAreaNotifications()
        {
            for (int i = Notifications.Count - 1; i >= 0; i--)
            {
                var notification = Notifications[i];
                if (notification.UserName.Contains("Area", StringComparison.OrdinalIgnoreCase) ||
                    notification.Message.Contains("Area '", StringComparison.OrdinalIgnoreCase))
                {
                    Notifications.RemoveAt(i);
                    if (UnreadNotifications.Contains(notification))
                    {
                        UnreadNotifications.Remove(notification);
                    }
                }
            }
        }

        // ADD: Get count of unread area notifications
        public int GetUnreadAreaNotificationsCount()
        {
            int count = 0;
            foreach (var notification in UnreadNotifications)
            {
                if (notification.UserName.Contains("Area", StringComparison.OrdinalIgnoreCase) ||
                    notification.Message.Contains("Area '", StringComparison.OrdinalIgnoreCase))
                {
                    count++;
                }
            }
            return count;
        }



        public void AddDistrictSyncNotification(string districtTitle, string clientTitle, bool isSuccess, string additionalInfo = "")
{
    string message;
    string avatarSource;
    string timeAgo = "Just now";
    
    // Create enhanced message for districts
    string clientInfo = !string.IsNullOrEmpty(clientTitle) && clientTitle != "Unknown Client" 
        ? $" for client '{clientTitle}'" 
        : "";
    
    string extraInfo = !string.IsNullOrEmpty(additionalInfo) ? $" - {additionalInfo}" : "";
    
    if (isSuccess)
    {
        message = $"District '{districtTitle}'{clientInfo} synced successfully ✓{extraInfo}";
        avatarSource = "pack://application:,,,/Front_essetrack;component/Assets/success.png";
    }
        else
        {
            message = $"Failed to sync District '{districtTitle}'{clientInfo} ✗{extraInfo}";
            avatarSource = "pack://application:,,,/Front_essetrack;component/Assets/failed.png";
        }    var notification = new NotificationItem(
        isSuccess ? "District Sync Success" : "District Sync Failed",
        message,
        timeAgo,
        avatarSource,
        false
    );
    
    Notifications.Insert(0, notification);
    UnreadNotifications.Insert(0, notification);
    
    // Limit notifications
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

// ADD: Method to add district removal notification
public void AddDistrictRemovalNotification(string districtTitle, string clientTitle)
{
    string clientInfo = !string.IsNullOrEmpty(clientTitle) && clientTitle != "Unknown Client" 
        ? $" from client '{clientTitle}'" 
        : "";
        
    var notification = new NotificationItem(
        "District Removed",
        $"District '{districtTitle}'{clientInfo} was removed from sync queue",
        "Just now",
        "pack://application:,,,/Front_essetrack;component/Assets/info.png",
        false
    );
    
    Notifications.Insert(0, notification);
    UnreadNotifications.Insert(0, notification);
}

// ADD: Method to add district sync error with detailed information
public void AddDistrictSyncErrorNotification(string districtTitle, string clientTitle, string errorMessage)
{
    string clientInfo = !string.IsNullOrEmpty(clientTitle) && clientTitle != "Unknown Client" 
        ? $" for client '{clientTitle}'" 
        : "";
        
    var notification = new NotificationItem(
        "District Sync Error",
        $"District '{districtTitle}'{clientInfo} sync failed: {errorMessage}",
        "Just now",
        "pack://application:,,,/Front_essetrack;component/Assets/failed.png",
        false
    );
    
    Notifications.Insert(0, notification);
    UnreadNotifications.Insert(0, notification);
}

// ADD: Clear only district-related notifications
public void ClearDistrictNotifications()
{
    for (int i = Notifications.Count - 1; i >= 0; i--)
    {
        var notification = Notifications[i];
        if (notification.UserName.Contains("District", StringComparison.OrdinalIgnoreCase) ||
            notification.Message.Contains("District '", StringComparison.OrdinalIgnoreCase))
        {
            Notifications.RemoveAt(i);
            if (UnreadNotifications.Contains(notification))
            {
                UnreadNotifications.Remove(notification);
            }
        }
    }
}

// ADD: Get count of unread district notifications
public int GetUnreadDistrictNotificationsCount()
{
    int count = 0;
    foreach (var notification in UnreadNotifications)
    {
        if (notification.UserName.Contains("District", StringComparison.OrdinalIgnoreCase) ||
            notification.Message.Contains("District '", StringComparison.OrdinalIgnoreCase))
        {
            count++;
        }
    }
    return count;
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