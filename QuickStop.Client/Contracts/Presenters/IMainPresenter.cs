using QuickStop.Client.Contracts.Views;

namespace QuickStop.Client.Contracts.Presenters
{
    /// <summary>
    /// Represents the Presenter for <see cref="Client.Views.MainForm"/>.
    /// </summary>
    public interface IMainPresenter
    {
        IMainView View { get; }
    }
}