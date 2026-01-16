using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoApp.DTO.shared;

namespace TodoApp.Rules
{
    public class TareasRules
    {
        //======================================================================
        #region mtd_Crear_Validation
        public static void mtd_Crear_Validation(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, ref tbl_Tareas obj_pTarea)
        {
            //······································································
            obj_pEdoBase = new TodoApp.DTO.shared.clsEstadoBase { Ok = true, MsgErr = string.Empty };
            //······································································
            obj_pTarea.fld_fecha_alta = DateTime.Now; // Asignamos fecha servidor
            //······································································
        }//fin mtd_Crear_Validation
        #endregion
        //======================================================================
        #region mtd_Actualizar_Validation
        public static void mtd_Actualizar_Validation(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, out tbl_HistorialCambios var_pHistorial,  ref tbl_Tareas obj_pTareaModificada, ref tbl_Tareas obj_pTareaOriginal)
        {
            //······································································
            obj_pEdoBase = new TodoApp.DTO.shared.clsEstadoBase { Ok = true, MsgErr = string.Empty };
            //······································································
            var_pHistorial = new tbl_HistorialCambios();
            // Se detecta si se cambió el estado para registrar historial.
            if ((obj_pEdoBase.Ok) && (obj_pTareaOriginal.fld_id_tipo_estado != obj_pTareaModificada.fld_id_tipo_estado))
            {
                //······································································
                var_pHistorial = new tbl_HistorialCambios
                {
                    fld_id_tarea = obj_pTareaOriginal.fld_id,
                    fld_id_tipo_estado_anterior = obj_pTareaOriginal.fld_id_tipo_estado,
                    fld_id_tipo_estado_actual = obj_pTareaModificada.fld_id_tipo_estado,
                    fld_fecha_alta = DateTime.Now
                };
                //······································································
            }
            else
            {
                var_pHistorial = null;
            }//fin if
            //······································································
            // Se actualiza los datos de la tarea original con los nuevos.
            obj_pTareaOriginal.fld_nombre = obj_pTareaModificada.fld_nombre;
            obj_pTareaOriginal.fld_detalle = obj_pTareaModificada.fld_detalle;
            obj_pTareaOriginal.fld_prioridad = obj_pTareaModificada.fld_prioridad;
            obj_pTareaOriginal.fld_id_tipo_estado = obj_pTareaModificada.fld_id_tipo_estado;
            //······································································
        }//fin mtd_Actualizar_Validation
        #endregion
        //======================================================================
    }//fin TareasRules

}//fin TodoApp.Rules
