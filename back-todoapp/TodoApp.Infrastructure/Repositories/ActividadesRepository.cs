using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TodoApp.DTO.interfaces;
using TodoApp.DTO.shared;
using TodoApp.Infrastructure.Data;

namespace TodoApp.Infrastructure.Repositories
{

    public class ActividadesRepository : IActividadesRepository
    {
        //==============================================================================
        private readonly ApplicationDbContext _context;
        //==============================================================================
        public ActividadesRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        //==============================================================================
        #region GetAll
        public List<tbl_Actividades> GetAll(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase)
        {
            //······································································
            List<tbl_Actividades> lst_xResultado = new List<tbl_Actividades>();
            obj_pEdoBase = new TodoApp.DTO.shared.clsEstadoBase { Ok = true, MsgErr = string.Empty };
            //······································································
            try
            {
                //······································································
                // Se usa .Include para traer la descripción del estado (JOIN)
                lst_xResultado = _context.tbl_Actividades.AsNoTracking()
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
        public List<tbl_Actividades> GetById(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, int int_pId)
        {
            //······································································
            List<tbl_Actividades> lst_xResultado = new List<tbl_Actividades>();
            obj_pEdoBase = new TodoApp.DTO.shared.clsEstadoBase { Ok = true, MsgErr = string.Empty };
            //······································································
            try
            {
                //······································································
                lst_xResultado = _context.tbl_Actividades.AsNoTracking()
                               .Where(xReg => xReg.fld_id == int_pId).ToList<tbl_Actividades>();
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
        #region Add
        public void Add(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, tbl_Actividades obj_pDatos)
        {
            //······································································
            obj_pEdoBase = new TodoApp.DTO.shared.clsEstadoBase { Ok = true, MsgErr = string.Empty };
            //······································································
            try
            {
                //······································································
                _context.tbl_Actividades.Add(obj_pDatos);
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
        #region Update
        public void Update(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, tbl_Actividades obj_pDatos)
        {
            //······································································
            obj_pEdoBase = new TodoApp.DTO.shared.clsEstadoBase { Ok = true, MsgErr = string.Empty };
            //······································································
            try
            {
                //······································································
                _context.tbl_Actividades.Update(obj_pDatos);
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
        #region Delete
        public void Delete(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, int int_pId)
        {
            //······································································
            obj_pEdoBase = new TodoApp.DTO.shared.clsEstadoBase { Ok = true, MsgErr = string.Empty };
            //······································································
            // Se usa transacción para asegurar que se borre todo o nada
            using var var_xTransaction = _context.Database.BeginTransaction();
            //······································································
            try
            {
                //······································································
                // Eliminar primero las tareas relacionadas con la actividad.
                _context.tbl_Tareas
                        .Where(xReg => xReg.fld_id_actividad == int_pId)
                        .ExecuteDeleteAsync();
                //······································································
                // Eliminar la actividad.
                _context.tbl_Actividades
                        .Where(xReg => xReg.fld_id == int_pId)
                        .ExecuteDeleteAsync();
                //······································································
                var_xTransaction.Commit();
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
    }//fin ActividadesRepository

}//fin TodoApp.Infrastructure.Repositories