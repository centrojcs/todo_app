using TodoApp.DTO.shared;

namespace TodoApp.DTO.interfaces
{
    public interface IActividadesRepository
    {
        List<tbl_Actividades> GetAll(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase);
        List<tbl_Actividades> GetById(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, int int_pId);
        void Add(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, tbl_Actividades obj_pDatos);
        public void Update(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, tbl_Actividades obj_pDatos);
        public void Delete(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, int int_pId);
    }
}
