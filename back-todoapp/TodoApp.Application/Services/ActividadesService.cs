using TodoApp.DTO.interfaces;
using TodoApp.DTO.shared;

namespace TodoApp.Application.Services
{

    public class ActividadesService : IActividadesService
    {
        //======================================================================
        private readonly IActividadesRepository _actividadesRepo;
        //======================================================================
        public ActividadesService(IActividadesRepository actividadesRepo)
        {
            _actividadesRepo = actividadesRepo;
        }
        //======================================================================
        #region mtd_ObtenerTodos
        public List<tbl_Actividades> mtd_ObtenerTodos(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase)
        {
            //······································································           
            return _actividadesRepo.GetAll(out obj_pEdoBase);
            //······································································
        }
        #endregion
        //======================================================================
        #region mtd_ObtenerPorId
        public List<tbl_Actividades> mtd_ObtenerPorId(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, int int_pId)
        {
            return _actividadesRepo.GetById(out obj_pEdoBase, int_pId);
        }
        #endregion
        //======================================================================
        #region mtd_Crear
        public void mtd_Crear(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, tbl_Actividades obj_pDatos)
        {
            //······································································
            _actividadesRepo.Add(out obj_pEdoBase, obj_pDatos);
            //······································································
        }//fin mtd_Crear
        #endregion
        //======================================================================
        #region mtd_Actualizar
        public void mtd_Actualizar(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, tbl_Actividades obj_pDatos)
        {
            //······································································
            _actividadesRepo.Update(out obj_pEdoBase, obj_pDatos);
            //······································································
        }//fin mtd_Actualizar
        #endregion
        //======================================================================
        #region mtd_Eliminar
        public void mtd_Eliminar(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, int int_pId)
        {
            //······································································
            _actividadesRepo.Delete(out obj_pEdoBase, int_pId);
            //······································································
        }
        #endregion
        //======================================================================
    }//fin ActividadesService

}//fin TodoApp.Application.Services