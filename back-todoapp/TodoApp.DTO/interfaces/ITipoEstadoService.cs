using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoApp.DTO.shared;

namespace TodoApp.DTO.interfaces
{
    public interface ITipoEstadoService
    {
        List<tbl_TipoEstado> mtd_ObtenerTodos(out TodoApp.DTO.shared.clsEstadoBase obj_pTipoEstado);
    }
}
