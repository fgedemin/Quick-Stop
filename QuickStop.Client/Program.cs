using QuickStop.Client.Contracts.Presenters;
using QuickStop.Client.Contracts.Views;
using QuickStop.Client.Presenters;
using QuickStop.Client.Views;
using QuickStop.Infrastructure.Contracts;
using QuickStop.Infrastructure.Repositories;
using QuickStop.Infrastructure.ModelStreams;
using System;
using System.IO;
using System.Windows.Forms;

using Microsoft.Extensions.DependencyInjection;

namespace QuickStop.Client
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            using var provider = Register(Path.GetDirectoryName(Application.ExecutablePath));

            Application.Run(provider.GetRequiredService<IMainPresenter>().View as MainForm);
        }

        /// <summary>
        /// Creates a <see cref="ServiceProvider"/> to handle Dependency Injection.
        /// </summary>
        /// <param name="baseDirectory">The base directory of a text file to be injected in a Serializer.</param>
        /// <returns><see cref="ServiceProvider"/></returns>
        static ServiceProvider Register(string baseDirectory)
        {
            return new ServiceCollection()
                .AddSingleton<IHotelRoomModelStream>(_ => new HotelRoomModelStream(baseDirectory))
                .AddSingleton<IHotelBookModelStream>(_ => new HotelBookModelStream(baseDirectory))
                .AddSingleton<IMainView, MainForm>()
                .AddSingleton<IHotelRoomDetailsView, HotelRoomDetailsForm>()
                .AddSingleton<IHotelBookingView, HotelBookingForm>()
                .AddSingleton<IReferenceView, ReferenceForm>()
                .AddSingleton<IHotelRoomRepository, HotelRoomRepository>()
                .AddSingleton<IHotelBookRepository, HotelBookRepository>()
                .AddSingleton<IHotelBookingPresenter, HotelBookingPresenter>()
                .AddSingleton<IHotelRoomDetailsPresenter, HotelRoomDetailsPresenter>()
                .AddSingleton<IMainPresenter, MainPresenter>()
                .BuildServiceProvider(
#if DEBUG
                    new ServiceProviderOptions { ValidateOnBuild = true }
#endif
                );
        }
    }
}
