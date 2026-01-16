namespace TodoApp.API.Models
{
    public class HistorialCambios
    {
        public int frm_id { get; set; }
        public int frm_id_tarea { get; set; }
        public int? frm_id_tipo_estado_anterior { get; set; }
        public string? frm_nombre_tipo_estado_anterior { get; set; }
        public int frm_id_tipo_estado_actual { get; set; }
        public string? frm_nombre_tipo_estado_actual { get; set; }
        public DateTime frm_fecha_alta { get; set; }
    }
}
