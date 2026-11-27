using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RRHH.API.Entities
{
    [Table("employees")]
    public class EmployeeEntity : BaseEntity
    {
        [Required]
        [Column("first_name")]
        public string? FirstName { get; set; }

        [Column("last_name")]
        public string? LastName { get; set; }

        [Column("dni")]
        public string? Dni { get; set; }

        [Column("gender")]
        public string? Gender { get; set; }

        public virtual IEnumerable<FeedbackEntity>? Feedbacks { get; set; }
    }
}