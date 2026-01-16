using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using TodoApp.DTO.interfaces;
using TodoApp.DTO.shared;
using TodoApp.Infrastructure.Data;

namespace TodoApp.Infrastructure.Repositories
{
    public class HistorialCambiosRepository : IHistorialCambiosRepository
    {
        //==============================================================================
        private readonly ApplicationDbContext _context;
        //==============================================================================
        public HistorialCambiosRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        //==============================================================================
        #region GetByIdTareas
        public List<tbl_HistorialCambios> GetByIdTareas(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, int int_pId)
        {
            //······································································
            List<tbl_HistorialCambios> lst_xResultado = new List<tbl_HistorialCambios>();
            obj_pEdoBase = new TodoApp.DTO.shared.clsEstadoBase { Ok = true, MsgErr = string.Empty };
            //······································································
            try
            {
                //······································································
                lst_xResultado = _context.tbl_HistorialCambios.AsNoTracking()
                               .Include(h => h.TipoEstado_Anterior)
                               .Include(h => h.TipoEstado_Actual)
                               // Filtramos por la tarea que nos piden
                               .Where(h => h.fld_id_tarea == int_pId)
                               // Ordenamos por fecha (el más reciente primero)
                               .OrderByDescending(h => h.fld_fecha_alta)
                               .ToList();
                //······································································
            }
            catch (SqliteException ex)
            {
                obj_pEdoBase.Ok = false;
                obj_pEdoBase.MsgErr = ex.Message;
            }
            catch (Exception ex)
            {
                obj_pEdoBase.Ok = false;
                obj_pEdoBase.MsgErr = ex.Message;
            }
            //······································································
            return lst_xResultado;
            //······································································
        }//fin GetByIdTareas
        #endregion
        //==============================================================================
        #region Add
        public void Add(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, tbl_HistorialCambios obj_pHistorial)
        {
            //······································································
            obj_pEdoBase = new TodoApp.DTO.shared.clsEstadoBase { Ok = true, MsgErr = string.Empty };
            //······································································
            try
            {
                //······································································
                _context.tbl_HistorialCambios.Add(obj_pHistorial);
                _context.SaveChanges();
                //······································································
            }
            catch (DbUpdateException ex)
            {
                obj_pEdoBase.Ok = false;
                obj_pEdoBase.MsgErr = ex.Message;
            }
            catch (SqliteException ex)
            {
                obj_pEdoBase.Ok = false;
                obj_pEdoBase.MsgErr = ex.Message;
            }
            catch (Exception ex)
            {
                obj_pEdoBase.Ok = false;
                obj_pEdoBase.MsgErr = ex.Message;
            }
            //······································································
        }//fin Add
        #endregion
        //==============================================================================
    }//fin HistorialCambiosRepository

}//fin TodoApp.Infrastructure.Repositories