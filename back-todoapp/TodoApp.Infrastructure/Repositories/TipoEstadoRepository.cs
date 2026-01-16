using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using TodoApp.DTO.interfaces;
using TodoApp.DTO.shared;
using TodoApp.Infrastructure.Data;

namespace TodoApp.Infrastructure.Repositories
{
    public class TipoEstadoRepository : ITipoEstadoRepository
    {
        //==============================================================================
        private readonly ApplicationDbContext _context;
        //==============================================================================
        public TipoEstadoRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        //==============================================================================
        #region GetAll
        public List<tbl_TipoEstado> GetAll(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase)
        {
            //······································································
            List< tbl_TipoEstado > lst_xResultado = new List<tbl_TipoEstado>();
            obj_pEdoBase = new TodoApp.DTO.shared.clsEstadoBase { Ok = true, MsgErr = string.Empty };
            //······································································
            try
            {
                //······································································
                lst_xResultado = _context.tbl_TiposEstado.AsNoTracking().ToList();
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
        }//fin GetAll
        #endregion
        //==============================================================================
    }//fin TipoEstadoRepository

}//fin TodoApp.Infrastructure.Repositories