using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TodoApp.API.Models
{
    public class Tareas
    {
        public int frm_id { get; set; }

        [Required]
        public int frm_id_actividad { get; set; }

        [Required]
        [MaxLength(150)]
        public string frm_nombre { get; set; }
        public string? frm_detalle { get; set; }
        [Required]
        public int frm_id_tipo_estado { get; set; }
        public string? frm_nombre_tipo_estado { get; set; }
        [Required]
        public string frm_prioridad { get; set; }
    }
}
