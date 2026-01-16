using TodoApp.DTO.interfaces;
using TodoApp.DTO.shared;
using TodoApp.Rules;

namespace TodoApp.Application.Services
{
    
    public class TareasService : ITareasService
    {
        //======================================================================
        private readonly ITareasRepository _tareasRepo;
        private readonly IHistorialCambiosRepository _historialRepo;
        //======================================================================
        public TareasService(ITareasRepository tareasRepo, IHistorialCambiosRepository historialRepo)
        {
            _tareasRepo = tareasRepo;
            _historialRepo = historialRepo;
        }
        //======================================================================
        #region mtd_ObtenerTodos
        public List<tbl_Tareas> mtd_ObtenerTodos(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase)
        {
            //······································································           
            return _tareasRepo.GetAll(out obj_pEdoBase);
            //······································································
        }
        #endregion
        //======================================================================
        #region mtd_ObtenerPorId
        public List<tbl_Tareas> mtd_ObtenerPorId(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, int int_pId)
        {
            return _tareasRepo.GetById(out obj_pEdoBase, int_pId);
        }
        #endregion
        //======================================================================
        #region mtd_ObtenerPorIdActividad
        public List<tbl_Tareas> mtd_ObtenerPorIdActividad(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, int int_pId)
        {
            return _tareasRepo.GetByIdActividad(out obj_pEdoBase, int_pId);
        }
        #endregion
        //======================================================================
        #region mtd_Crear
        public void mtd_Crear(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, tbl_Tareas obj_pTarea)
        {
            //······································································
            obj_pEdoBase = new TodoApp.DTO.shared.clsEstadoBase { Ok = true, MsgErr = string.Empty };
            //······································································
            TareasRules.mtd_Crear_Validation(out obj_pEdoBase, ref obj_pTarea);
            _tareasRepo.Add(out obj_pEdoBase, obj_pTarea);
            //······································································
        }//fin mtd_Crear
        #endregion
        //======================================================================
        #region mtd_Actualizar
        public void mtd_Actualizar(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, tbl_Tareas obj_pTareaModificada)
        {

            //······································································
            // Se obtiene la tarea ORIGINAL de la BD antes de cambiarla.
            tbl_Tareas obj_xTareaOriginal = _tareasRepo.GetById(out obj_pEdoBase, obj_pTareaModificada.fld_id).FirstOrDefault();
            //······································································
            tbl_HistorialCambios var_xHistorial = new tbl_HistorialCambios();
            //······································································
            TareasRules.mtd_Actualizar_Validation(out obj_pEdoBase, out var_xHistorial, ref obj_pTareaModificada, ref obj_xTareaOriginal);
            //······································································
            // Se guarda el rastro en el historial. 
            if (var_xHistorial is not null) _historialRepo.Add(out obj_pEdoBase, var_xHistorial);
            // Se persiste los cambios.
            _tareasRepo.Update(out obj_pEdoBase, obj_xTareaOriginal);
            //······································································
        }//fin mtd_Actualizar
        #endregion
        //======================================================================
        #region mtd_Eliminar
        public void mtd_Eliminar(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, int int_pId)
        {
            //······································································
            _tareasRepo.Delete(out obj_pEdoBase, int_pId);
            //······································································
        }
        #endregion
        //======================================================================
    }//fin TareasService

}//fin TodoApp.Application.Services