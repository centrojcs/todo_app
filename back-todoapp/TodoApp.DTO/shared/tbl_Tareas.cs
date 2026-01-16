using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TodoApp.DTO.shared
{
    [Table("tbl_tareas")]
    public class tbl_Tareas
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int fld_id { get; set; }


        [Required]
        [Column("fld_id_actividad")]
        public int fld_id_actividad { get; set; }
        [ForeignKey("fld_id_actividad")]
        public virtual tbl_Actividades Actividades { get; set; }


        [Required]
        [MaxLength(150)]
        public string fld_nombre { get; set; }
        public string? fld_detalle { get; set; }
        

        [Column("fld_id_tipo_estado")]
        public int fld_id_tipo_estado { get; set; }
        [ForeignKey("fld_id_tipo_estado")]
        public virtual tbl_TipoEstado TipoEstado { get; set; }


        public string fld_prioridad { get; set; }
        public DateTime fld_fecha_alta { get; set; }

    }
}
