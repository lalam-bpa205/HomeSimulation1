using System.ComponentModel.DataAnnotations;

namespace HomeSimulation1.Areas.Admin.ViewModels.Position
{
    public record UpdatePositionVM
    {
        public int Id {  get; set; }
        [Required(ErrorMessage = "Name is required...")]
        [StringLength(25, ErrorMessage = "Name  can't be exceed 25 characters")]
        [MinLength(3, ErrorMessage = "Name should contain at least 3 characters")]
        public string Name { get; set; }
    }
}
