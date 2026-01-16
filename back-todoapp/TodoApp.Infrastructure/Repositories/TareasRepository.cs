using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TodoApp.DTO.interfaces;
using TodoApp.DTO.shared;
using TodoApp.Infrastructure.Data;

namespace TodoApp.Infrastructure.Repositories
{

    public class TareasRepository : ITareasRepository
    {
        //==============================================================================
        private readonly ApplicationDbContext _context;
        //==============================================================================
        public TareasRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        //==============================================================================
        #region GetAll
        public List<tbl_Tareas> GetAll(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase)
        {
            //······································································
            List<tbl_Tareas> lst_xResultado = new List<tbl_Tareas>();
            obj_pEdoBase = new TodoApp.DTO.shared.clsEstadoBase { Ok = true, MsgErr = string.Empty };
            //······································································
            // DbUpdateException
            try
            {
                //······································································
                // Se usa .Include para traer la descripción del estado (JOIN)
                lst_xResultado = _context.tbl_Tareas.AsNoTracking()
                               .Include(xReg => xReg.TipoEstado)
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
        }//fin GetAll
        #endregion
        //==============================================================================
        #region GetById
        public List<tbl_Tareas> GetById(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, int int_pId)
        {
            //······································································
            List<tbl_Tareas> lst_xResultado = new List<tbl_Tareas>();
            obj_pEdoBase = new TodoApp.DTO.shared.clsEstadoBase { Ok = true, MsgErr = string.Empty };
            //······································································
            try
            {
                //······································································
                lst_xResultado = _context.tbl_Tareas.AsNoTracking()
                               .Include(xReg => xReg.TipoEstado)
                               .Where(xReg => xReg.fld_id == int_pId).ToList<tbl_Tareas>();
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
        }//fin GetById
        #endregion
        //==============================================================================
        #region GetByIdActividad
        public List<tbl_Tareas> GetByIdActividad(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, int int_pId)
        {
            //······································································
            List<tbl_Tareas> lst_xResultado = new List<tbl_Tareas>();
            obj_pEdoBase = new TodoApp.DTO.shared.clsEstadoBase { Ok = true, MsgErr = string.Empty };
            //······································································
            try
            {
                //······································································
                lst_xResultado = _context.tbl_Tareas.AsNoTracking()
                               .Include(xReg => xReg.TipoEstado)
                               .Where(xReg => xReg.fld_id_actividad == int_pId).ToList<tbl_Tareas>();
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
        }//fin GetByIdActividad
        #endregion
        //==============================================================================
        #region GetByEstado
        public List<tbl_Tareas> GetByEstado(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, int int_pId)
        {
            //······································································
            List<tbl_Tareas> lst_xResultado = new List<tbl_Tareas>();
            obj_pEdoBase = new TodoApp.DTO.shared.clsEstadoBase { Ok = true, MsgErr = string.Empty };
            //······································································
            try
            {
                //······································································
                lst_xResultado = _context.tbl_Tareas.AsNoTracking()
                               .Include(xReg => xReg.TipoEstado)
                               .Where(xReg => xReg.fld_id_tipo_estado == int_pId)
                               .ToList<tbl_Tareas>();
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
        }//fin GetByEstado
        #endregion
        //==============================================================================
        #region Add
        public void Add(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, tbl_Tareas obj_pTarea)
        {
            //······································································
            obj_pEdoBase = new TodoApp.DTO.shared.clsEstadoBase { Ok = true, MsgErr = string.Empty };
            //······································································
            try
            {
                //······································································
                _context.tbl_Tareas.Add(obj_pTarea);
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
        #region Delete
        public void Delete(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, int int_pId)
        {
            //······································································
            obj_pEdoBase = new TodoApp.DTO.shared.clsEstadoBase { Ok = true, MsgErr = string.Empty };
            //······································································
            try
            {
                //······································································
                var var_xItem = _context.tbl_Tareas.Find(int_pId);
                if (var_xItem != null)
                {
                    _context.tbl_Tareas.Remove(var_xItem);
                    _context.SaveChanges();
                }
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
        }//fin Delete
        #endregion
        //==============================================================================
        #region Update
        public void Update(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, tbl_Tareas obj_pTarea)
        {
            //······································································
            obj_pEdoBase = new TodoApp.DTO.shared.clsEstadoBase { Ok = true, MsgErr = string.Empty };
            //······································································
            try
            {

                //······································································
                obj_pTarea.TipoEstado = null;
                obj_pTarea.Actividades = null;
                //······································································
                _context.tbl_Tareas.Update(obj_pTarea);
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
        }//fin Update
        #endregion
        //==============================================================================
    }//fin TareasRepository
    
}//fin TodoApp.Infrastructure.Repositories