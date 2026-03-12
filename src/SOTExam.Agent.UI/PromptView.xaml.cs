using System.Windows;

namespace SOTExam.Agent.UI;

internal partial class PromptView : System.Windows.Controls.UserControl
{
    public event Action? ConfirmRequested;
    public event Action? CancelRequested;

    public string Value => InputTextBox.Text.Trim();

    public PromptView(PromptViewModel viewModel)
    {
        InitializeComponent();
        ApplyViewModel(viewModel);
    }

    private void ApplyViewModel(PromptViewModel viewModel)
    {
        TopBarTitleText.Text = viewModel.TopBarTitle;
        TopBarSubtitleText.Text = viewModel.TopBarSubtitle;

        HeroBadgeText.Text = viewModel.HeroBadge;
        HeroTitleText.Text = viewModel.HeroTitle;
        HeroDescriptionText.Text = viewModel.HeroDescription;

        FieldLabelText.Text = viewModel.InputField.Label;
        FieldHelperText.Text = viewModel.InputField.HelperText;
        InputTextBox.Text = viewModel.InputField.InitialValue;
        InputTextBox.ToolTip = viewModel.InputField.Placeholder;

        CancelButtonElement.Content = viewModel.CancelAction;
        ConfirmButtonElement.Content = viewModel.ConfirmAction;
    }

    private void OnConfirmClick(object sender, RoutedEventArgs e)
    {
        ConfirmRequested?.Invoke();
    }

    private void OnCancelClick(object sender, RoutedEventArgs e)
    {
        CancelRequested?.Invoke();
    }
}
