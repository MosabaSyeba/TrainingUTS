using Microsoft.Extensions.Logging;
using TrainingUTS.Services;
using TrainingUTS.Shared.Services;
using System;
using System.Net.Http;
using Microsoft.Maui.Devices; // Diperlukan untuk DeviceInfo

namespace TrainingUTS
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            builder.Services.AddMauiBlazorWebView();
            builder.Services.AddSingleton<IFormFactor, FormFactor>();

            // --- Bagian yang Diubah: Penentuan Base URL Dinamis ---
            string baseAddress = string.Empty;

            // Hanya gunakan 10.0.2.2 jika aplikasi dijalankan pada Android Emulator
            // Dalam mode DEBUG, ini adalah skenario yang paling umum.
#if DEBUG
            if (DeviceInfo.Platform == DevicePlatform.Android)
            {
                // Android Emulator ke PC Host
                baseAddress = "http://10.0.2.2:5259";
            }
            else if (DeviceInfo.Platform == DevicePlatform.iOS || DeviceInfo.Platform == DevicePlatform.MacCatalyst || DeviceInfo.Platform == DevicePlatform.WinUI)
            {
                // iOS Simulator, Mac Catalyst, atau Windows menggunakan localhost
                baseAddress = "http://localhost:5259";
            }
            else
            {
                // Default fallback (misalnya, jika dijalankan di perangkat fisik, gunakan IP ini)
                // CATATAN: Ganti "192.168.X.X" dengan IP komputer Anda jika menggunakan HP fisik
                baseAddress = "http://localhost:5259";
            }
#else
            // Untuk mode Release atau Production (Ganti dengan URL API yang di-hosting)
            baseAddress = "https://production.yourapi.com";
#endif

            builder.Services.AddScoped(sp => new HttpClient
            {
                BaseAddress = new Uri(baseAddress)
            });
            builder.Services.AddScoped<ITrainerService, TrainerService>();
            builder.Services.AddScoped<ICourseService, CourseService>();


#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
