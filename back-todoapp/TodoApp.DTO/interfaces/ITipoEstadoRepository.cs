using TodoApp.DTO.shared;

namespace TodoApp.DTO.interfaces
{
    public interface ITipoEstadoRepository
    {
        List<tbl_TipoEstado> GetAll(out TodoApp.DTO.shared.clsEstadoBase obj_pTipoEstado);
    }
}
