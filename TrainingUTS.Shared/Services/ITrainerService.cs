using System.Collections.Generic;
using System.Threading.Tasks;
using TrainingUTS.Shared.DTOs; // Membutuhkan DTOs untuk parameter dan return type

// WAJIB: Menambahkan namespace
namespace TrainingUTS.Shared.Services
{
    public interface ITrainerService
    {
        // READ & SEARCH
        Task<List<TrainerDto>> GetTrainers(string searchTerm = "");
        // DELETE
        Task DeleteTrainer(int id);
        // GET BY ID (Detail & Edit)
        Task<TrainerDetailDto> GetTrainerDetails(int id);
        // CREATE (POST)
        Task<TrainerDto> CreateTrainer(TrainerCreateUpdateDto trainerDto);
        // UPDATE (PUT)
        Task UpdateTrainer(int id, TrainerCreateUpdateDto trainerDto);
    }
}
