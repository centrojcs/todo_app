using TodoApp.DTO.shared;

namespace TodoApp.DTO.interfaces
{
    public interface ITareasRepository
    {
        List<tbl_Tareas> GetAll(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase);
        List<tbl_Tareas> GetById(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, int int_pId);
        List<tbl_Tareas> GetByIdActividad(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, int int_pId);
        List<tbl_Tareas> GetByEstado(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, int int_pId);
        void Add(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, tbl_Tareas obj_pTarea);
        void Delete(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, int int_pId);
        void Update(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, tbl_Tareas obj_pTarea);
    }
}
