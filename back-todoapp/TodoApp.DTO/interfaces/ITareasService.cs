using TodoApp.DTO.shared;

namespace TodoApp.DTO.interfaces
{
    public interface ITareasService
    {
        List<tbl_Tareas> mtd_ObtenerTodos(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase);
        List<tbl_Tareas> mtd_ObtenerPorId(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, int int_pId);
        List<tbl_Tareas> mtd_ObtenerPorIdActividad(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, int int_pId);
        void mtd_Crear(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, tbl_Tareas obj_pTarea);
        void mtd_Actualizar(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, tbl_Tareas obj_pTareaModificada);
        void mtd_Eliminar(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, int int_pId);
    }
}