using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;

namespace SOTExam.Agent.UI;

internal partial class DashboardView : System.Windows.Controls.UserControl
{
    public event Func<Task>? RefreshRequested;
    public event Func<Task>? StartServiceRequested;
    public event Func<Task>? StopServiceRequested;
    public event Action? OpenLogsRequested;
    public event Action? HideRequested;
    public event Action? ExitRequested;

    public DashboardView()
    {
        InitializeComponent();
        Loaded += (_, _) => ApplyResponsiveLayout();
        SizeChanged += (_, _) => ApplyResponsiveLayout();

        RefreshButtonElement.Content = UiCopy.Actions.RefreshStatus;
        StartServiceButtonElement.Content = UiCopy.Actions.StartService;
        StopServiceButtonElement.Content = UiCopy.Actions.StopService;
        OpenLogsButtonElement.Content = UiCopy.Actions.OpenLogs;
        HideButtonElement.Content = UiCopy.Actions.HideApp;
        ExitButtonElement.Content = UiCopy.Actions.ExitApp;
    }

    public void Apply(DashboardViewModel viewModel)
    {
        var copy = viewModel.Status.Copy;

        StatusBadgeText.Text = copy.BadgeText;
        StatusBadge.Background = ToBrush(viewModel.Status.Palette.BadgeBackColor);
        StatusBadgeText.Foreground = ToBrush(viewModel.Status.Palette.BadgeForeColor);

        HeadlineText.Text = copy.Title;
        SubheadText.Text = copy.Description;
        LastCheckedText.Text = viewModel.LastCheckedText;

        ImpactText.Text = copy.Impact;
        ActionIntroText.Text = copy.ActionIntro;
        Step1Text.Text = copy.Steps.Length > 0 ? $"1. {copy.Steps[0]}" : "1.";
        Step2Text.Text = copy.Steps.Length > 1 ? $"2. {copy.Steps[1]}" : "2.";
        Step3Text.Text = copy.Steps.Length > 2 ? $"3. {copy.Steps[2]}" : "3.";
        SupportNoteText.Text = copy.SupportNote;

        DeviceText.Text = viewModel.DeviceName;
        SessionText.Text = viewModel.SessionText;
        UpdatedText.Text = viewModel.UpdatedText;
        VersionText.Text = viewModel.VersionText;
        BridgeText.Text = viewModel.BridgeUrl;
        LogsText.Text = viewModel.LogsPath;
        StartServiceButtonElement.IsEnabled = viewModel.Status.Tone != StatusTone.Online;
        StopServiceButtonElement.IsEnabled = viewModel.Status.Tone == StatusTone.Online;
    }

    private async void OnRefreshClick(object sender, RoutedEventArgs e)
    {
        if (RefreshRequested is null)
        {
            return;
        }

        try
        {
            IsEnabled = false;
            await RefreshRequested.Invoke();
        }
        finally
        {
            IsEnabled = true;
        }
    }

    private void OnOpenLogsClick(object sender, RoutedEventArgs e)
    {
        OpenLogsRequested?.Invoke();
    }

    private async void OnStartServiceClick(object sender, RoutedEventArgs e)
    {
        if (StartServiceRequested is null)
        {
            return;
        }

        try
        {
            IsEnabled = false;
            await StartServiceRequested.Invoke();
        }
        finally
        {
            IsEnabled = true;
        }
    }

    private async void OnStopServiceClick(object sender, RoutedEventArgs e)
    {
        if (StopServiceRequested is null)
        {
            return;
        }

        try
        {
            IsEnabled = false;
            await StopServiceRequested.Invoke();
        }
        finally
        {
            IsEnabled = true;
        }
    }

    private void OnHideClick(object sender, RoutedEventArgs e)
    {
        HideRequested?.Invoke();
    }

    private void OnExitClick(object sender, RoutedEventArgs e)
    {
        ExitRequested?.Invoke();
    }

    private static SolidColorBrush ToBrush(System.Drawing.Color color)
    {
        return new SolidColorBrush(System.Windows.Media.Color.FromArgb(color.A, color.R, color.G, color.B));
    }

    private void ApplyResponsiveLayout()
    {
        if (ActualWidth < 1040)
        {
            ApplyNarrowLayout();
            return;
        }

        ApplyWideLayout();
    }

    private void ApplyWideLayout()
    {
        TopBarGrid.ColumnDefinitions[0].Width = new GridLength(1, GridUnitType.Star);
        TopBarGrid.ColumnDefinitions[1].Width = new GridLength(300);
        TopBarGrid.RowDefinitions[0].Height = GridLength.Auto;
        Grid.SetColumn(TopIdentityBlock, 0);
        Grid.SetRow(TopIdentityBlock, 0);
        Grid.SetColumn(TopSummaryBlock, 1);
        Grid.SetRow(TopSummaryBlock, 0);
        TopSummaryBlock.Margin = new Thickness(0);

        HeroGrid.ColumnDefinitions[0].Width = new GridLength(1, GridUnitType.Star);
        HeroGrid.ColumnDefinitions[1].Width = new GridLength(300);
        HeroGrid.RowDefinitions[0].Height = GridLength.Auto;
        Grid.SetColumn(HeroMainBlock, 0);
        Grid.SetRow(HeroMainBlock, 0);
        Grid.SetColumn(HeroInfoBlock, 1);
        Grid.SetRow(HeroInfoBlock, 0);
        HeroMainBlock.Margin = new Thickness(0, 0, 20, 0);
        HeroInfoBlock.Margin = new Thickness(0);

        BodyGrid.ColumnDefinitions[0].Width = new GridLength(1, GridUnitType.Star);
        BodyGrid.ColumnDefinitions[1].Width = new GridLength(1, GridUnitType.Star);
        BodyGrid.RowDefinitions[0].Height = new GridLength(1, GridUnitType.Star);
        Grid.SetColumn(ActionCard, 0);
        Grid.SetRow(ActionCard, 0);
        Grid.SetColumn(DetailsCard, 1);
        Grid.SetRow(DetailsCard, 0);
        ActionCard.Margin = new Thickness(0, 0, 10, 0);
        DetailsCard.Margin = new Thickness(10, 0, 0, 0);
    }

    private void ApplyNarrowLayout()
    {
        TopBarGrid.ColumnDefinitions[0].Width = new GridLength(1, GridUnitType.Star);
        TopBarGrid.ColumnDefinitions[1].Width = new GridLength(0);
        TopBarGrid.RowDefinitions[0].Height = GridLength.Auto;
        if (TopBarGrid.RowDefinitions.Count == 1)
        {
            TopBarGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        }

        Grid.SetColumn(TopIdentityBlock, 0);
        Grid.SetRow(TopIdentityBlock, 0);
        Grid.SetColumn(TopSummaryBlock, 0);
        Grid.SetRow(TopSummaryBlock, 1);
        TopSummaryBlock.Margin = new Thickness(0, 10, 0, 0);

        HeroGrid.ColumnDefinitions[0].Width = new GridLength(1, GridUnitType.Star);
        HeroGrid.ColumnDefinitions[1].Width = new GridLength(0);
        HeroGrid.RowDefinitions[0].Height = GridLength.Auto;
        if (HeroGrid.RowDefinitions.Count == 1)
        {
            HeroGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        }

        Grid.SetColumn(HeroMainBlock, 0);
        Grid.SetRow(HeroMainBlock, 0);
        Grid.SetColumn(HeroInfoBlock, 0);
        Grid.SetRow(HeroInfoBlock, 1);
        HeroMainBlock.Margin = new Thickness(0, 0, 0, 12);
        HeroInfoBlock.Margin = new Thickness(0);

        BodyGrid.ColumnDefinitions[0].Width = new GridLength(1, GridUnitType.Star);
        BodyGrid.ColumnDefinitions[1].Width = new GridLength(0);
        BodyGrid.RowDefinitions[0].Height = GridLength.Auto;
        if (BodyGrid.RowDefinitions.Count == 1)
        {
            BodyGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        }
        else
        {
            BodyGrid.RowDefinitions[1].Height = new GridLength(1, GridUnitType.Star);
        }

        Grid.SetColumn(ActionCard, 0);
        Grid.SetRow(ActionCard, 0);
        Grid.SetColumn(DetailsCard, 0);
        Grid.SetRow(DetailsCard, 1);
        ActionCard.Margin = new Thickness(0, 0, 0, 12);
        DetailsCard.Margin = new Thickness(0);
    }
}
