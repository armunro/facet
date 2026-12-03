using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Facet.Ui.Wpf.Controls;
using Facet.Ui.Wpf.Demo.Models;

namespace Facet.Ui.Wpf.Demo.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private string _selectedSection = "Dashboard";
        private bool _isSidebarCompact = false;
        private string _searchQuery = string.Empty;
        private double _sliderValue = 68.0;
        private bool _toggleState1 = true;
        private bool _toggleState2 = false;
        private string _inputText = "Facet.Ui.Wpf High Density Interface";
        private string _statusMessage = "All systems operational";

        public event PropertyChangedEventHandler? PropertyChanged;

        public string SelectedSection
        {
            get => _selectedSection;
            set
            {
                if (_selectedSection != value)
                {
                    _selectedSection = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsSidebarCompact
        {
            get => _isSidebarCompact;
            set
            {
                if (_isSidebarCompact != value)
                {
                    _isSidebarCompact = value;
                    OnPropertyChanged();
                }
            }
        }

        public string SearchQuery
        {
            get => _searchQuery;
            set
            {
                if (_searchQuery != value)
                {
                    _searchQuery = value;
                    OnPropertyChanged();
                }
            }
        }

        public double SliderValue
        {
            get => _sliderValue;
            set
            {
                if (Math.Abs(_sliderValue - value) > 0.001)
                {
                    _sliderValue = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool ToggleState1
        {
            get => _toggleState1;
            set
            {
                if (_toggleState1 != value)
                {
                    _toggleState1 = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool ToggleState2
        {
            get => _toggleState2;
            set
            {
                if (_toggleState2 != value)
                {
                    _toggleState2 = value;
                    OnPropertyChanged();
                }
            }
        }

        public string InputText
        {
            get => _inputText;
            set
            {
                if (_inputText != value)
                {
                    _inputText = value;
                    OnPropertyChanged();
                }
            }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set
            {
                if (_statusMessage != value)
                {
                    _statusMessage = value;
                    OnPropertyChanged();
                }
            }
        }

        public ObservableCollection<ServerMetric> Servers { get; } = new();
        public ObservableCollection<ProjectTask> Tasks { get; } = new();
        public ObservableCollection<LogMessage> Logs { get; } = new();
        public ObservableCollection<FacetLogEntry> TelemetryLogs { get; } = new();
        public ObservableCollection<string> Tags { get; } = new();
        public ObservableCollection<double> ThroughputHistory { get; } = new();
        public ObservableCollection<double> CpuHistory { get; } = new();
        public ObservableCollection<double> MemoryHistory { get; } = new();

        private double _numericSampleValue = 42.0;
        public double NumericSampleValue
        {
            get => _numericSampleValue;
            set
            {
                if (Math.Abs(_numericSampleValue - value) > 0.001)
                {
                    _numericSampleValue = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool _isCommandPaletteOpen;
        public bool IsCommandPaletteOpen
        {
            get => _isCommandPaletteOpen;
            set
            {
                if (_isCommandPaletteOpen != value)
                {
                    _isCommandPaletteOpen = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand NavigateCommand { get; }
        public ICommand ToggleSidebarCommand { get; }
        public ICommand RefreshDataCommand { get; }
        public ICommand OpenCommandPaletteCommand { get; }
        public ICommand AddSampleLogCommand { get; }

        public MainViewModel()
        {
            OpenCommandPaletteCommand = new RelayCommand(_ =>
            {
                IsCommandPaletteOpen = true;
            });
            NavigateCommand = new RelayCommand(param =>
            {
                if (param is string section)
                {
                    SelectedSection = section;
                }
            });

            ToggleSidebarCommand = new RelayCommand(_ =>
            {
                IsSidebarCompact = !IsSidebarCompact;
            });

            RefreshDataCommand = new RelayCommand(_ =>
            {
                StatusMessage = $"Data refreshed at {DateTime.Now:HH:mm:ss}";
            });

            AddSampleLogCommand = new RelayCommand(_ =>
            {
                var levels = new[] { FacetLogLevel.Info, FacetLogLevel.Warning, FacetLogLevel.Error, FacetLogLevel.Debug, FacetLogLevel.Trace };
                var r = new Random();
                var lvl = levels[r.Next(levels.Length)];
                TelemetryLogs.Add(new FacetLogEntry($"Sample telemetry event at {DateTime.Now:HH:mm:ss.fff} (code: 0x{r.Next(0x1000, 0xFFFF):X4})", lvl, "DevConsole"));
            });

            LoadSampleData();
        }

        private void LoadSampleData()
        {
            Servers.Add(new ServerMetric { ServerId = "SRV-US-01", Name = "US-East Production Primary", Region = "us-east-1", CpuUsage = 34.2, MemoryUsage = 68.5, Status = "Online", StatusVariant = FacetBadgeVariant.Success, Latency = "14ms" });
            Servers.Add(new ServerMetric { ServerId = "SRV-US-02", Name = "US-West Database Cluster", Region = "us-west-2", CpuUsage = 82.0, MemoryUsage = 91.2, Status = "High Load", StatusVariant = FacetBadgeVariant.Warning, Latency = "32ms" });
            Servers.Add(new ServerMetric { ServerId = "SRV-EU-01", Name = "EU-Central API Gateway", Region = "eu-central-1", CpuUsage = 18.7, MemoryUsage = 42.1, Status = "Online", StatusVariant = FacetBadgeVariant.Success, Latency = "88ms" });
            Servers.Add(new ServerMetric { ServerId = "SRV-AP-01", Name = "AP-East Edge Cache", Region = "ap-east-1", CpuUsage = 55.4, MemoryUsage = 62.0, Status = "Online", StatusVariant = FacetBadgeVariant.Success, Latency = "124ms" });
            Servers.Add(new ServerMetric { ServerId = "SRV-BACKUP", Name = "Cold Storage & Analytics", Region = "us-east-2", CpuUsage = 5.1, MemoryUsage = 14.8, Status = "Standby", StatusVariant = FacetBadgeVariant.Muted, Latency = "22ms" });

            Tasks.Add(new ProjectTask { Id = "FACET-101", Title = "Implement high density WPF framework", Assignee = "A. Munro", Priority = "Critical", PriorityVariant = FacetBadgeVariant.Danger, IsCompleted = true, DueDate = DateTime.Today.AddDays(1) });
            Tasks.Add(new ProjectTask { Id = "FACET-102", Title = "Design dark blue/slate color palette", Assignee = "A. Munro", Priority = "High", PriorityVariant = FacetBadgeVariant.Warning, IsCompleted = true, DueDate = DateTime.Today.AddDays(2) });
            Tasks.Add(new ProjectTask { Id = "FACET-103", Title = "Build top menu & left navigation controls", Assignee = "A. Munro", Priority = "High", PriorityVariant = FacetBadgeVariant.Primary, IsCompleted = true, DueDate = DateTime.Today.AddDays(3) });
            Tasks.Add(new ProjectTask { Id = "FACET-104", Title = "Minimal border radius & compact margin theme", Assignee = "A. Munro", Priority = "Medium", PriorityVariant = FacetBadgeVariant.Secondary, IsCompleted = true, DueDate = DateTime.Today.AddDays(4) });
            Tasks.Add(new ProjectTask { Id = "FACET-105", Title = "Demonstration showcase application", Assignee = "A. Munro", Priority = "High", PriorityVariant = FacetBadgeVariant.Primary, IsCompleted = true, DueDate = DateTime.Today.AddDays(5) });

            Logs.Add(new LogMessage { Timestamp = "12:00:01", Level = "INFO", LevelVariant = FacetBadgeVariant.Info, Message = "Facet.Ui.Wpf theme resources loaded successfully.", Source = "Facet.Ui.Wpf.Core" });
            Logs.Add(new LogMessage { Timestamp = "12:00:04", Level = "SUCCESS", LevelVariant = FacetBadgeVariant.Success, Message = "Primary & Secondary palettes registered (Cyan/Violet).", Source = "VellumTheme" });
            Logs.Add(new LogMessage { Timestamp = "12:00:09", Level = "WARN", LevelVariant = FacetBadgeVariant.Warning, Message = "GPU acceleration fallback checked.", Source = "RenderEngine" });
            Logs.Add(new LogMessage { Timestamp = "12:00:15", Level = "INFO", LevelVariant = FacetBadgeVariant.Info, Message = "High density layout metrics initialized.", Source = "LayoutSystem" });

            TelemetryLogs.Add(new FacetLogEntry("Facet.Ui.Wpf system runtime initialized in 14ms.", FacetLogLevel.Info, "Facet.Ui.Wpf.Core"));
            TelemetryLogs.Add(new FacetLogEntry("WPF Direct3D 11 rendering pipeline verified.", FacetLogLevel.Debug, "RenderEngine"));
            TelemetryLogs.Add(new FacetLogEntry("Connected to US-East primary cluster node (SRV-US-01).", FacetLogLevel.Info, "Network"));
            TelemetryLogs.Add(new FacetLogEntry("Cluster memory pool utilization reached 50%.", FacetLogLevel.Warning, "ClusterMonitor"));
            TelemetryLogs.Add(new FacetLogEntry("Automatic garbage collection cycle completed: freed 42 MB.", FacetLogLevel.Trace, "GC"));
            TelemetryLogs.Add(new FacetLogEntry("Node SRV-US-02 cpu spike (82.0%) exceeded threshold.", FacetLogLevel.Warning, "Telemetry"));

            ThroughputHistory.Add(820);
            ThroughputHistory.Add(940);
            ThroughputHistory.Add(1100);
            ThroughputHistory.Add(1050);
            ThroughputHistory.Add(1250);
            ThroughputHistory.Add(1380);
            ThroughputHistory.Add(1290);
            ThroughputHistory.Add(1420);

            CpuHistory.Add(22);
            CpuHistory.Add(35);
            CpuHistory.Add(28);
            CpuHistory.Add(45);
            CpuHistory.Add(38);
            CpuHistory.Add(52);
            CpuHistory.Add(41);
            CpuHistory.Add(38.4);

            MemoryHistory.Add(58);
            MemoryHistory.Add(60);
            MemoryHistory.Add(61);
            MemoryHistory.Add(62);
            MemoryHistory.Add(63);
            MemoryHistory.Add(62.5);
            MemoryHistory.Add(64);
            MemoryHistory.Add(64.2);

            Tags.Add("WPF");
            Tags.Add("Dark Gray");
            Tags.Add("Minimal Border Radius");
            Tags.Add("High Usable Space");
            Tags.Add(".NET 8.0");
        }

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
