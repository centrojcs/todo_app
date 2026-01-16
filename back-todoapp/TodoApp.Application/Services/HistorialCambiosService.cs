using TodoApp.DTO.interfaces;

namespace TodoApp.Application.Services
{

    public class HistorialCambiosService: IHistorialCambiosService
    {
        //======================================================================
        private readonly IHistorialCambiosRepository _historialRepo;
        //======================================================================
        public HistorialCambiosService(IHistorialCambiosRepository historialRepo)
        {
            _historialRepo = historialRepo;
        }
        //======================================================================
        public List<DTO.shared.tbl_HistorialCambios> mtd_ObtenerPorIdTarea(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, int int_pId)
        {
            //······································································           
            return _historialRepo.GetByIdTareas(out obj_pEdoBase, int_pId);
            //······································································           
        }
        //======================================================================
    }//fin HistorialCambiosService

}//fin TodoApp.Application.Services
