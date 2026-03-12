namespace SOTExam.Agent.UI;

internal sealed record FormFieldPresentation(
    string Label,
    string HelperText,
    string Placeholder,
    string InitialValue);

internal sealed record HandshakeFormViewModel(
    string WindowTitle,
    string TopBarTitle,
    string TopBarSubtitle,
    string TopBarPillText,
    string HeroBadge,
    string HeroTitle,
    string HeroDescription,
    string ChecklistTitle,
    string ChecklistBody,
    string CardTitle,
    string CardHelper,
    FormFieldPresentation JoinTokenField,
    FormFieldPresentation DeviceField,
    FormFieldPresentation BackendField,
    string CancelAction,
    string ConfirmAction);

internal sealed record PromptViewModel(
    string WindowTitle,
    string TopBarTitle,
    string TopBarSubtitle,
    string HeroBadge,
    string HeroTitle,
    string HeroDescription,
    FormFieldPresentation InputField,
    string CancelAction,
    string ConfirmAction);
