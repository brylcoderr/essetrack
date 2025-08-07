using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace Front_essetrack.Controls
{
    public partial class CircularProgressBar : UserControl
    {
        public static readonly DependencyProperty FinishedProgressProperty =
            DependencyProperty.Register(nameof(FinishedProgress), typeof(double), typeof(CircularProgressBar),
                new PropertyMetadata(0.0, OnProgressChanged));

        public static readonly DependencyProperty InProgressProgressProperty =
            DependencyProperty.Register(nameof(InProgressProgress), typeof(double), typeof(CircularProgressBar),
                new PropertyMetadata(0.0, OnProgressChanged));

        public double FinishedProgress
        {
            get => (double)GetValue(FinishedProgressProperty);
            set => SetValue(FinishedProgressProperty, value);
        }

        public double InProgressProgress
        {
            get => (double)GetValue(InProgressProgressProperty);
            set => SetValue(InProgressProgressProperty, value);
        }

        public CircularProgressBar()
        {
            InitializeComponent();
            UpdateArcs();
        }

        private static void OnProgressChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is CircularProgressBar progressBar)
            {
                progressBar.UpdateArcs();
            }
        }

        private void UpdateArcs()
        {
            UpdateFinishedArc();
            UpdateInProgressArc();
        }

        private void UpdateFinishedArc()
        {
            double angle = (FinishedProgress / 100) * 360;
            double radians = angle * Math.PI / 180;

            double x = 90 + 80 * Math.Sin(radians);
            double y = 90 - 80 * Math.Cos(radians);

            ProgressArcFinished.Point = new Point(x, y);
            ProgressArcFinished.IsLargeArc = angle > 180;
        }

        private void UpdateInProgressArc()
        {
            double angle = (InProgressProgress / 100) * 360;
            double radians = angle * Math.PI / 180;

            double x = 90 + 80 * Math.Sin(radians);
            double y = 90 - 80 * Math.Cos(radians);

            ProgressArcInProgress.Point = new Point(x, y);
            ProgressArcInProgress.IsLargeArc = angle > 180;
        }

        public void AnimateProgress()
        {
            var finishedAnimation = new DoubleAnimation
            {
                To = FinishedProgress,
                Duration = TimeSpan.FromSeconds(0.5),
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
            };

            var inProgressAnimation = new DoubleAnimation
            {
                To = InProgressProgress,
                Duration = TimeSpan.FromSeconds(0.5),
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
            };

            BeginAnimation(FinishedProgressProperty, finishedAnimation);
            BeginAnimation(InProgressProgressProperty, inProgressAnimation);
        }
    }
} 