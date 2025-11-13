using System.Collections.Generic;
using System.Threading.Tasks;
using TrainingUTS.Shared.DTOs; 

namespace TrainingUTS.Shared.Services
{
    public interface ICourseService
    {
        Task<List<CourseDto>> GetCourses(string searchTerm = "");
        Task DeleteCourse(int id);
        Task<CourseDto> GetCourseDetails(int id);
        Task<CourseDto> CreateCourse(CourseCreateUpdateDto courseDto);
        Task UpdateCourse(int id, CourseCreateUpdateDto courseDto);
    }
}
