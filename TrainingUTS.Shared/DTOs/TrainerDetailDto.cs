using System.Collections.Generic;
namespace TrainingUTS.Shared.DTOs
{
    public class TrainerDetailDto : TrainerDto 
    {
        public List<CourseDto> Courses { get; set; } = new List<CourseDto>();
    }
}
