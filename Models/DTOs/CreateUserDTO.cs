using System.ComponentModel.DataAnnotations;

namespace TodoAPI.Models.DTOs
{
    public class CreateUserRequestDTO
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [EmailAddress]
        public string Email { get; set; }
    }

    public class CreateUserResponseDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
    }
}
