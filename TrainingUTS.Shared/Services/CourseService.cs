using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using TrainingUTS.Shared.DTOs;
using TrainingUTS.Shared.Services;
using System;

// UBAH DARI TrainingUTS.Services MENJADI TrainingUTS.Web.Services
namespace TrainingUTS.Shared.Services
{
    public class CourseService(HttpClient httpClient) : ICourseService
    {
        private const string ApiBaseUrl = "api/EnglishCourses";
        private readonly HttpClient httpClient = httpClient;

        // --- READ & SEARCH (Untuk CourseList.razor) ---
        public async Task<List<CourseDto>> GetCourses(string searchTerm = "")
        {
            var url = string.IsNullOrEmpty(searchTerm)
                             ? ApiBaseUrl
                             : $"{ApiBaseUrl}?search={Uri.EscapeDataString(searchTerm)}";

            var courses = await httpClient.GetFromJsonAsync<List<CourseDto>>(url);
            return courses ?? new List<CourseDto>();
        }

        // --- GET BY ID (Untuk Detail & Edit) ---
        public async Task<CourseDto> GetCourseDetails(int id)
        {
            var response = await httpClient.GetAsync($"{ApiBaseUrl}/{id}");
            response.EnsureSuccessStatusCode();

            var course = await response.Content.ReadFromJsonAsync<CourseDto>();
            return course ?? throw new InvalidOperationException($"Course with ID {id} not found.");
        }

        // --- CREATE (POST) ---
        public async Task<CourseDto> CreateCourse(CourseCreateUpdateDto courseDto)
        {
            var response = await httpClient.PostAsJsonAsync(ApiBaseUrl, courseDto);
            response.EnsureSuccessStatusCode();

            var createdCourse = await response.Content.ReadFromJsonAsync<CourseDto>();
            return createdCourse ?? throw new InvalidOperationException("Failed to get created course data.");
        }

        // --- UPDATE (PUT) ---
        public async Task UpdateCourse(int id, CourseCreateUpdateDto courseDto)
        {
            var response = await httpClient.PutAsJsonAsync($"{ApiBaseUrl}/{id}", courseDto);
            response.EnsureSuccessStatusCode();
        }

        // --- DELETE (Untuk CourseList.razor) ---
        public async Task DeleteCourse(int id)
        {
            var response = await httpClient.DeleteAsync($"{ApiBaseUrl}/{id}");
            response.EnsureSuccessStatusCode();
        }
    }
}
