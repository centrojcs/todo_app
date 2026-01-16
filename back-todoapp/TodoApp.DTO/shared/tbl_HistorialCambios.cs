using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TodoApp.DTO.shared
{
    [Table("tbl_historial_cambios")]
    public class tbl_HistorialCambios
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int fld_id { get; set; }


        [Column("fld_id_tarea")]
        public int fld_id_tarea { get; set; }
        [ForeignKey("fld_id_tarea")]
        public virtual tbl_Tareas Tareas { get; set; }


        [Column("fld_id_tipo_estado_anterior")]
        public int? fld_id_tipo_estado_anterior { get; set; }
        [ForeignKey("fld_id_tipo_estado_anterior")]
        public virtual tbl_TipoEstado? TipoEstado_Anterior { get; set; }


        [Column("fld_id_tipo_estado_actual")]
        public int fld_id_tipo_estado_actual { get; set; }
        [ForeignKey("fld_id_tipo_estado_actual")]
        public virtual tbl_TipoEstado TipoEstado_Actual { get; set; }

        public DateTime fld_fecha_alta { get; set; }
    }
}
