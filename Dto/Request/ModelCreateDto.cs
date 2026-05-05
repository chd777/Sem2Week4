using System.ComponentModel.DataAnnotations;
namespace Sem2Week4.Dto.Request
{
    public class ModelCreateDto
    {
        [Required]
        public string Title { get; set; }

        [Range (10, 30)]
        public int Credits { get; set; }
        [Range(1,int.MaxValue)]
        public int CourseId { get; set; }

    }
}
