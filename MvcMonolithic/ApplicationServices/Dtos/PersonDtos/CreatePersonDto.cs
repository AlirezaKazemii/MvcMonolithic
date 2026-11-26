using System.ComponentModel.DataAnnotations;

namespace MvcMonolithic.ApplicationServices.Dtos.PersonDtos
{
    public class CreatePersonDto
    {
        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }
    }
}