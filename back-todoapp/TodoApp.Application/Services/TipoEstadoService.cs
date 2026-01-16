using TodoApp.DTO.interfaces;
using TodoApp.DTO.shared;

namespace TodoApp.Application.Services
{
    
    public class TipoEstadoService : ITipoEstadoService
    {
        //======================================================================
        private readonly ITipoEstadoRepository _tipoEstadoRepo;
        //======================================================================
        public TipoEstadoService(ITipoEstadoRepository tipoEstadoRepo)
        {
            _tipoEstadoRepo = tipoEstadoRepo;
        }
        //======================================================================
        public List<tbl_TipoEstado> mtd_ObtenerTodos(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase)
        {
            //······································································           
            return _tipoEstadoRepo.GetAll(out obj_pEdoBase);
            //······································································
        }//fin mtd_ObtenerTodos
        //======================================================================
    }//fin TipoEstadoService

}//fin TodoApp.Application.Services
