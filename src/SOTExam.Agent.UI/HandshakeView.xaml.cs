using System.Windows;

namespace SOTExam.Agent.UI;

internal partial class HandshakeView : System.Windows.Controls.UserControl
{
    public event Action? ConfirmRequested;
    public event Action? CancelRequested;

    public string JoinIntentToken => JoinIntentTokenBox.Text.Trim();
    public string DeviceId => DeviceIdBox.Text.Trim();
    public string BackendBaseUrl => BackendBaseUrlBox.Text.Trim();

    internal HandshakeView(HandshakeFormViewModel viewModel)
    {
        InitializeComponent();
        ApplyViewModel(viewModel);
    }

    private void ApplyViewModel(HandshakeFormViewModel viewModel)
    {
        TopBarTitleText.Text = viewModel.TopBarTitle;
        TopBarSubtitleText.Text = viewModel.TopBarSubtitle;
        TopBarPillText.Text = viewModel.TopBarPillText;

        HeroBadgeText.Text = viewModel.HeroBadge;
        HeroTitleText.Text = viewModel.HeroTitle;
        HeroDescriptionText.Text = viewModel.HeroDescription;

        ChecklistTitleText.Text = viewModel.ChecklistTitle;
        ChecklistBodyText.Text = viewModel.ChecklistBody;

        CardTitleText.Text = viewModel.CardTitle;
        CardHelperText.Text = viewModel.CardHelper;

        JoinTokenLabelText.Text = viewModel.JoinTokenField.Label;
        JoinTokenHelperText.Text = viewModel.JoinTokenField.HelperText;
        JoinIntentTokenBox.Text = viewModel.JoinTokenField.InitialValue;
        JoinIntentTokenBox.ToolTip = viewModel.JoinTokenField.Placeholder;

        DeviceLabelText.Text = viewModel.DeviceField.Label;
        DeviceHelperText.Text = viewModel.DeviceField.HelperText;
        DeviceIdBox.Text = viewModel.DeviceField.InitialValue;
        DeviceIdBox.ToolTip = viewModel.DeviceField.Placeholder;

        BackendLabelText.Text = viewModel.BackendField.Label;
        BackendHelperText.Text = viewModel.BackendField.HelperText;
        BackendBaseUrlBox.Text = viewModel.BackendField.InitialValue;
        BackendBaseUrlBox.ToolTip = viewModel.BackendField.Placeholder;

        CancelButtonElement.Content = viewModel.CancelAction;
        ConfirmButtonElement.Content = viewModel.ConfirmAction;
    }

    private void OnCancelClick(object sender, RoutedEventArgs e)
    {
        CancelRequested?.Invoke();
    }

    private void OnConfirmClick(object sender, RoutedEventArgs e)
    {
        ConfirmRequested?.Invoke();
    }
}
