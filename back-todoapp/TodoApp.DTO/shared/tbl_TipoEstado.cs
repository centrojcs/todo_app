using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TodoApp.DTO.shared
{
    [Table("tbl_tipo_estado")]
    public class tbl_TipoEstado
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int fld_id { get; set; }
        [Required]
        [MaxLength(70)]
        public string fld_nombre { get; set; }

    }
}
