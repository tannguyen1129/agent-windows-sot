namespace SOTExam.Agent.UI;

internal static class HandshakeFormViewModelFactory
{
    public static HandshakeFormViewModel Create()
    {
        return new HandshakeFormViewModel(
            UiCopy.App.Name,
            UiCopy.App.Name,
            UiCopy.Handshake.ManualHandshake,
            UiCopy.App.SecureLocalHandshake,
            UiCopy.App.SupportFlow,
            UiCopy.Handshake.HeroTitle,
            UiCopy.Handshake.HeroDescription,
            UiCopy.Handshake.BeforeYouContinue,
            UiCopy.Handshake.Checklist,
            UiCopy.Handshake.ConnectionParameters,
            UiCopy.Handshake.ConnectionHint,
            new FormFieldPresentation(
                UiCopy.Handshake.JoinToken,
                UiCopy.Handshake.JoinTokenHelp,
                UiCopy.Handshake.JoinTokenPlaceholder,
                string.Empty),
            new FormFieldPresentation(
                UiCopy.Handshake.DeviceId,
                UiCopy.Handshake.DeviceIdHelp,
                UiCopy.Handshake.DevicePlaceholder,
                Environment.MachineName),
            new FormFieldPresentation(
                UiCopy.Handshake.BackendUrl,
                UiCopy.Handshake.BackendUrlHelp,
                UiCopy.Handshake.BackendPlaceholder,
                "https://sotvdi.umtoj.edu.vn"),
            UiCopy.Actions.Cancel,
            UiCopy.Actions.RunHandshake);
    }
}
