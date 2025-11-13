using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using TrainingUTS.Shared.Services;
using TrainingUTS.Web.Client.Services;
using System.Net.Http;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
// ... (Component setup) ...

builder.Services.AddScoped(sp => new HttpClient(new HttpClientHandler
{
    ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
})
{
    // Cek PORT! Pastikan 7222 adalah port yang benar untuk Server/Backend
    BaseAddress = new Uri("https://localhost:7222")
});
