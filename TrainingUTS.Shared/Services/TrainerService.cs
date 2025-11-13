using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using TrainingUTS.Shared.DTOs;
using TrainingUTS.Shared.Services;
using System;

public class TrainerService(HttpClient httpClient) : ITrainerService
{
    private const string ApiBaseUrl = "api/Trainers";

    // --- READ & SEARCH (Mengimplementasikan GetTrainers dari interface) ---
    public async Task<List<TrainerDto>> GetTrainers(string searchTerm = "")
    {
        var url = string.IsNullOrEmpty(searchTerm)
                      ? ApiBaseUrl
                      : $"{ApiBaseUrl}?search={Uri.EscapeDataString(searchTerm)}";
        var trainers = await httpClient.GetFromJsonAsync<List<TrainerDto>>(url);

        return trainers ?? new List<TrainerDto>();
    }

    // --- GET BY ID (Detail & Edit) (Mengimplementasikan GetTrainerDetails dari interface) ---
    public async Task<TrainerDetailDto> GetTrainerDetails(int id)
    {
        var response = await httpClient.GetAsync($"{ApiBaseUrl}/{id}");
        response.EnsureSuccessStatusCode();

        var trainer = await response.Content.ReadFromJsonAsync<TrainerDetailDto>();
        // Mengubah pesan error agar lebih spesifik
        return trainer ?? throw new InvalidOperationException($"Trainer Detail with ID {id} not found or data is null.");
    }

    // --- CREATE (POST) (Mengimplementasikan CreateTrainer dari interface) ---
    public async Task<TrainerDto> CreateTrainer(TrainerCreateUpdateDto trainerDto)
    {
        var response = await httpClient.PostAsJsonAsync(ApiBaseUrl, trainerDto);
        response.EnsureSuccessStatusCode();

        var createdTrainer = await response.Content.ReadFromJsonAsync<TrainerDto>();
        return createdTrainer ?? throw new InvalidOperationException("Failed to get created trainer data.");
    }

    // --- UPDATE (PUT) (Mengimplementasikan UpdateTrainer dari interface) ---
    public async Task UpdateTrainer(int id, TrainerCreateUpdateDto trainerDto)
    {
        var response = await httpClient.PutAsJsonAsync($"{ApiBaseUrl}/{id}", trainerDto);
        response.EnsureSuccessStatusCode();
    }

    // --- DELETE (Mengimplementasikan DeleteTrainer dari interface) ---
    public async Task DeleteTrainer(int id)
    {
        var response = await httpClient.DeleteAsync($"{ApiBaseUrl}/{id}");
        response.EnsureSuccessStatusCode();
    }
}
