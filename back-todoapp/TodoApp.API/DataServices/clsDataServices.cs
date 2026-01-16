using TodoApp.DTO.interfaces;
using TodoApp.DTO.shared;

namespace TodoApp.API.DataServices
{
    
    public class clsDataServices
    {
        //======================================================================
        #region iActividades
        public interface iActividades
        {
            List<Models.Actividades> mtd_ObtenerTodos(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase);
            List<Models.Actividades> mtd_ObtenerPorId(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, int pId);
            void mtd_Crear(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, Models.Actividades obj_pActividad);
            void mtd_Actualizar(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, Models.Actividades obj_pActividad);
            void mtd_Eliminar(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, int pId);

        }
        #endregion
        //======================================================================
        #region clsActividades
        public class clsActividades : iActividades
        {
            //======================================================================
            private readonly IActividadesService _actividadesService;
            //======================================================================
            public clsActividades(IActividadesService actividadesService)
            {
                _actividadesService = actividadesService;
            }
            //======================================================================
            #region mtd_ObtenerTodos
            public List<Models.Actividades> mtd_ObtenerTodos(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase)
            {
                //······································································
                List<Models.Actividades> lst_xResultado = new List<Models.Actividades>();
                obj_pEdoBase = new TodoApp.DTO.shared.clsEstadoBase { Ok = true, MsgErr = string.Empty };
                //······································································
                var var_xActividades = _actividadesService.mtd_ObtenerTodos(out obj_pEdoBase);
                lst_xResultado = mtd_Mapper_Obtener(ref var_xActividades);
                //······································································
                return lst_xResultado;
                //······································································
            }//fin mtd_ObtenerTodos
            #endregion
            //======================================================================
            #region mtd_ObtenerPorId
            public List<Models.Actividades> mtd_ObtenerPorId(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, int pId)
            {
                //······································································
                List<Models.Actividades> lst_xResultado = new List<Models.Actividades>();
                obj_pEdoBase = new TodoApp.DTO.shared.clsEstadoBase { Ok = true, MsgErr = string.Empty };
                //······································································
                var var_xActividades = _actividadesService.mtd_ObtenerPorId(out obj_pEdoBase, pId);
                lst_xResultado = mtd_Mapper_Obtener(ref var_xActividades);
                //······································································
                return lst_xResultado;
                //······································································
            }//fin mtd_ObtenerPorId
            #endregion
            //======================================================================
            #region mtd_Mapper_Obtener
            private List<Models.Actividades> mtd_Mapper_Obtener(ref List<tbl_Actividades> obj_pDatos)
            {
                //······································································
                List<Models.Actividades> lst_xResultado = new List<Models.Actividades>();
                //······································································
                foreach (var var_xItem in obj_pDatos)
                {
                    lst_xResultado.Add(new Models.Actividades
                    {
                        frm_id = var_xItem.fld_id,
                        frm_nombre = var_xItem.fld_nombre
                    });
                }
                //······································································
                return lst_xResultado;
                //······································································
            }//fin mtd_Mapper_Obtener
            #endregion
            //======================================================================
            #region mtd_Crear
            public void mtd_Crear(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, Models.Actividades obj_pActividad)
            {
                //······································································
                obj_pEdoBase = new TodoApp.DTO.shared.clsEstadoBase { Ok = true, MsgErr = string.Empty };
                //······································································
                var var_xActividad = mtd_Mapper_CrearActualizar(ref obj_pActividad);
                _actividadesService.mtd_Crear(out obj_pEdoBase, var_xActividad);
                //······································································
            }//fin mtd_Crear
            #endregion
            //======================================================================
            #region mtd_Actualizar
            public void mtd_Actualizar(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, Models.Actividades obj_pActividad)
            {
                //······································································
                var var_xActividad = mtd_Mapper_CrearActualizar(ref obj_pActividad);
                _actividadesService.mtd_Actualizar(out obj_pEdoBase, var_xActividad);
                //······································································
            }//fin mtd_Actualizar
            #endregion
            //======================================================================
            #region mtd_Mapper_CrearActualizar
            private tbl_Actividades mtd_Mapper_CrearActualizar(ref Models.Actividades obj_pDatos)
            {
                //······································································
                return new tbl_Actividades
                {
                    fld_id = (obj_pDatos.frm_id ?? 0),
                    fld_nombre = obj_pDatos.frm_nombre
                };
                //······································································
            }//fin mtd_Mapper_CrearActualizar
            #endregion
            //======================================================================
            #region mtd_Eliminar
            public void mtd_Eliminar(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, int pId)
            {
                //······································································
                _actividadesService.mtd_Eliminar(out obj_pEdoBase, pId);
                //······································································
            }//fin mtd_Eliminar
            #endregion
            //======================================================================
        }//fin clsActividades
        #endregion
        //======================================================================
        #region iTareas
        public interface iTareas
        {
            List<Models.Tareas> mtd_ObtenerTodos(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase);
            List<Models.Tareas> mtd_ObtenerPorId(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, int pId);
            List<Models.Tareas> mtd_ObtenerPorIdActividad(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, int pId);
            void mtd_Crear(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, Models.Tareas obj_pTareas);
            void mtd_Actualizar(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, Models.Tareas obj_pTareas);
            void mtd_Eliminar(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, int pId);
        }
        #endregion
        //======================================================================
        #region clsTareas
        public class clsTareas : iTareas
        {
            //======================================================================
            private readonly ITareasService _tareasService;
            //======================================================================
            public clsTareas(ITareasService tareasService)
            {
                _tareasService = tareasService;
            }
            //======================================================================
            #region mtd_ObtenerTodos
            public List<Models.Tareas> mtd_ObtenerTodos(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase)
            {
                //······································································
                List<Models.Tareas> lst_xResultado = new List<Models.Tareas>();
                obj_pEdoBase = new TodoApp.DTO.shared.clsEstadoBase { Ok = true, MsgErr = string.Empty };
                //······································································
                var var_xTareas = _tareasService.mtd_ObtenerTodos(out obj_pEdoBase);
                lst_xResultado = mtd_Mapper_Obtener(ref var_xTareas);
                //······································································
                return lst_xResultado;
                //······································································
            }//fin mtd_ObtenerTodos
            #endregion
            //======================================================================
            #region mtd_ObtenerPorId
            public List<Models.Tareas> mtd_ObtenerPorId(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, int pId)
            {
                //······································································
                List<Models.Tareas> lst_xResultado = new List<Models.Tareas>();
                obj_pEdoBase = new TodoApp.DTO.shared.clsEstadoBase { Ok = true, MsgErr = string.Empty };
                //······································································
                var var_xTareas = _tareasService.mtd_ObtenerPorId(out obj_pEdoBase, pId);
                lst_xResultado = mtd_Mapper_Obtener(ref var_xTareas);
                //······································································
                return lst_xResultado;
                //······································································
            }//fin mtd_ObtenerPorId
            #endregion
            //======================================================================
            #region mtd_ObtenerPorIdActividad
            public List<Models.Tareas> mtd_ObtenerPorIdActividad(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, int pId)
            {
                //······································································
                List<Models.Tareas> lst_xResultado = new List<Models.Tareas>();
                obj_pEdoBase = new TodoApp.DTO.shared.clsEstadoBase { Ok = true, MsgErr = string.Empty };
                //······································································
                var var_xTareas = _tareasService.mtd_ObtenerPorIdActividad(out obj_pEdoBase, pId);
                lst_xResultado = mtd_Mapper_Obtener(ref var_xTareas);
                //······································································
                return lst_xResultado;
                //······································································
            }//fin mtd_ObtenerPorIdActividad
            #endregion
            //======================================================================
            #region mtd_Mapper_Obtener
            private List<Models.Tareas> mtd_Mapper_Obtener(ref List<tbl_Tareas> obj_pDatos)
            {
                //······································································
                List<Models.Tareas> lst_xResultado = new List<Models.Tareas>();
                //······································································
                foreach (var var_xItem in obj_pDatos)
                {
                    lst_xResultado.Add(new Models.Tareas
                    {
                        frm_id = var_xItem.fld_id,
                        frm_id_actividad = var_xItem.fld_id_actividad,
                        frm_nombre = var_xItem.fld_nombre,
                        frm_detalle = var_xItem.fld_detalle,
                        frm_id_tipo_estado = var_xItem.fld_id_tipo_estado,
                        frm_nombre_tipo_estado = var_xItem.TipoEstado.fld_nombre,
                        frm_prioridad = var_xItem.fld_prioridad
                    });
                }
                //······································································
                return lst_xResultado;
                //······································································
            }//fin mtd_Mapper_Obtener
            #endregion
            //======================================================================
            #region mtd_Crear
            public void mtd_Crear(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, Models.Tareas obj_pTareas)
            {
                //······································································
                obj_pEdoBase = new TodoApp.DTO.shared.clsEstadoBase { Ok = true, MsgErr = string.Empty };
                //······································································
                var var_xTarea = mtd_Mapper_CrearActualizar(ref obj_pTareas);
                _tareasService.mtd_Crear(out obj_pEdoBase, var_xTarea);
                //······································································
            }//fin mtd_Crear
            #endregion
            //======================================================================
            #region mtd_Actualizar
            public void mtd_Actualizar(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, Models.Tareas obj_pTareas)
            {
                //······································································
                var var_xTarea = mtd_Mapper_CrearActualizar(ref obj_pTareas);
                _tareasService.mtd_Actualizar(out obj_pEdoBase, var_xTarea);
                //······································································
            }//fin mtd_Actualizar
            #endregion
            //======================================================================
            #region mtd_Mapper_CrearActualizar
            private tbl_Tareas mtd_Mapper_CrearActualizar(ref Models.Tareas obj_pDatos)
            {
                //······································································
                return new tbl_Tareas
                {
                    fld_id = obj_pDatos.frm_id,
                    fld_id_actividad = obj_pDatos.frm_id_actividad,
                    fld_nombre = obj_pDatos.frm_nombre,
                    fld_detalle = obj_pDatos.frm_detalle,
                    fld_id_tipo_estado = obj_pDatos.frm_id_tipo_estado,
                    fld_prioridad = obj_pDatos.frm_prioridad
                };
                //······································································
            }//fin mtd_Mapper_CrearNueva
            #endregion
            //======================================================================
            #region mtd_Eliminar
            public void mtd_Eliminar(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, int pId)
            {
                //······································································
                _tareasService.mtd_Eliminar(out obj_pEdoBase, pId);
                //······································································
            }//fin mtd_CrearNueva
            #endregion
            //======================================================================
        }//fin clsTareas
        #endregion
        //======================================================================
        #region iHistorialCambios
        public interface iHistorialCambios
        {
            List<Models.HistorialCambios> mtd_ObtenerPorIdTarea(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, int int_pId);
        }
        #endregion
        //======================================================================
        #region clsHistorialCambios
        public class clsHistorialCambios: iHistorialCambios
        {
            //======================================================================
            private readonly IHistorialCambiosService _historialCambiosService;
            //======================================================================
            public clsHistorialCambios(IHistorialCambiosService historialCambiosService)
            {
                _historialCambiosService = historialCambiosService;
            }
            //======================================================================
            #region mtd_ObtenerPorIdTarea
            public List<Models.HistorialCambios> mtd_ObtenerPorIdTarea(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase, int int_pId)
            {
                //······································································
                List<Models.HistorialCambios> lst_xResultado = new List<Models.HistorialCambios>();
                //······································································
                List<DTO.shared.tbl_HistorialCambios> lst_xDatosBase = _historialCambiosService.mtd_ObtenerPorIdTarea(out obj_pEdoBase, int_pId);
                lst_xResultado = mtd_Mapper_Obtener(ref lst_xDatosBase);
                //······································································
                return lst_xResultado;
                //······································································
            }//fin mtd_ObtenerPorIdTarea
            #endregion
            //======================================================================
            #region mtd_Mapper_Obtener
            private List<Models.HistorialCambios> mtd_Mapper_Obtener(ref List<tbl_HistorialCambios> lst_pDatos)
            {
                //······································································
                List<Models.HistorialCambios> lst_xResultado = new List<Models.HistorialCambios>();
                //······································································
                foreach (var var_xItem in lst_pDatos)
                {
                    lst_xResultado.Add(new Models.HistorialCambios
                    {
                        frm_id = var_xItem.fld_id,
                        frm_id_tarea = var_xItem.fld_id_tarea,
                        frm_id_tipo_estado_anterior = var_xItem.fld_id_tipo_estado_anterior,
                        frm_nombre_tipo_estado_anterior = var_xItem.TipoEstado_Anterior != null ? var_xItem.TipoEstado_Anterior.fld_nombre : null,
                        frm_id_tipo_estado_actual = var_xItem.fld_id_tipo_estado_actual,
                        frm_nombre_tipo_estado_actual = var_xItem.TipoEstado_Actual.fld_nombre,
                        frm_fecha_alta = var_xItem.fld_fecha_alta
                    });
                }
                //······································································
                return lst_xResultado;
                //······································································
            }//fin mtd_Mapper_Obtener
            #endregion
            //======================================================================
        }//fin clsHistorialCambios
        #endregion
        //======================================================================
        #region iTipoEstado
        public interface iTipoEstado
        {
            List<Models.TipoEstado> mtd_ObtenerTodos(out TodoApp.DTO.shared.clsEstadoBase obj_pTipoEstado);
        }
        #endregion
        //======================================================================
        #region clsTipoEstado
        public class clsTipoEstado : iTipoEstado
        {
            //======================================================================
            private readonly ITipoEstadoService _tipoEstadoService;
            //======================================================================
            public clsTipoEstado(ITipoEstadoService tipoEstadoService)
            {
                _tipoEstadoService = tipoEstadoService;
            }
            //======================================================================            
            #region mtd_ObtenerTodos
            public List<Models.TipoEstado> mtd_ObtenerTodos(out TodoApp.DTO.shared.clsEstadoBase obj_pEdoBase)
            {
                //······································································
                List<Models.TipoEstado> lst_xResultado = new List<Models.TipoEstado>();
                obj_pEdoBase = new TodoApp.DTO.shared.clsEstadoBase { Ok = true, MsgErr = string.Empty };
                //······································································
                var var_xTipoEstado = _tipoEstadoService.mtd_ObtenerTodos(out obj_pEdoBase);
                lst_xResultado = mtd_Mapper_ObtenerTodos(ref var_xTipoEstado);
                //······································································
                return lst_xResultado;
                //······································································
            }//fin mtd_ObtenerTodos
            #endregion
            //======================================================================
            #region mtd_Mapper_ObtenerTodos
            private List<Models.TipoEstado> mtd_Mapper_ObtenerTodos(ref List<tbl_TipoEstado> obj_pTipoEstado)
            {
                //······································································
                List<Models.TipoEstado> lst_xResultado = new List<Models.TipoEstado>();
                //······································································
                foreach (var var_xItem in obj_pTipoEstado)
                {
                    lst_xResultado.Add(new Models.TipoEstado
                    {
                        frm_id = var_xItem.fld_id,
                        frm_nombre = var_xItem.fld_nombre
                    });
                }
                //······································································
                return lst_xResultado;
                //······································································
            }//fin mtd_Mapper_ObtenerTodos
            #endregion
            //======================================================================
        }//fin clsTipoEstado
        #endregion
        //======================================================================
    }//fin clsDataServices

}//fin TodoApp.API.DataServices
