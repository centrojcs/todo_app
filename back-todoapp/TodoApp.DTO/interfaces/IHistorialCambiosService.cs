using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoApp.DTO.shared;

namespace TodoApp.DTO.interfaces
{
    public interface IHistorialCambiosService
    {
        List<DTO.shared.tbl_HistorialCambios> mtd_ObtenerPorIdTarea(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, int int_pId);
    }
}
