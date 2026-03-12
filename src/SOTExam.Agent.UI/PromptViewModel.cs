namespace SOTExam.Agent.UI;

internal static class PromptViewModelFactory
{
    public static PromptViewModel Create(string title, string defaultValue)
    {
        return new PromptViewModel(
            UiCopy.App.Name,
            UiCopy.App.Name,
            UiCopy.App.AdministrativeInput,
            UiCopy.App.SessionControl,
            title,
            UiCopy.Prompt.HeroDescription,
            new FormFieldPresentation(
                title,
                UiCopy.Prompt.ReviewHint,
                string.Empty,
                defaultValue),
            UiCopy.Actions.Cancel,
            UiCopy.Actions.Continue);
    }
}
