using TodoApp.DTO.shared;

namespace TodoApp.DTO.interfaces
{
    public interface IHistorialCambiosRepository
    {
        List<tbl_HistorialCambios> GetByIdTareas(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, int int_pId);
        void Add(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, tbl_HistorialCambios obj_pHistorial);
    }
}
