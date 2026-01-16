using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoApp.DTO.shared;

namespace TodoApp.DTO.interfaces
{
    public interface IActividadesService
    {
        List<tbl_Actividades> mtd_ObtenerTodos(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase);
        List<tbl_Actividades> mtd_ObtenerPorId(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, int int_pId);
        void mtd_Crear(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, tbl_Actividades obj_pDatos);
        void mtd_Actualizar(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, tbl_Actividades obj_pDatos);
        void mtd_Eliminar(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, int int_pId);
    }
}
