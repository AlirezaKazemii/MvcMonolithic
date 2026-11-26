using System.ComponentModel.DataAnnotations;

namespace MvcMonolithic.ApplicationServices.Dtos.PersonDtos
{
    public class UpdatePersonDto
    {
        public Guid Id { get; set; }

        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }
    }
}
