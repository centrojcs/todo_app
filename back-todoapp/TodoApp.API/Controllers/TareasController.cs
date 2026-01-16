using Microsoft.AspNetCore.Mvc;
using TodoApp.DTO.interfaces;
using TodoApp.DTO.shared;

namespace TodoApp.API.Controllers
{
    [Route(ApiRoutes.v1.Tareas)]
    [ApiController]
    public class TareasController : ControllerBase
    {
        private readonly DataServices.clsDataServices.iTareas _serviceData;

        public TareasController(DataServices.clsDataServices.iTareas serviceData)
        {
            _serviceData = serviceData;
        }

        [HttpGet]
        public IResult mtd_ObtenerTodos()
        {
            //······································································
            IResult obj_xResultado = Results.BadRequest();
            TodoApp.DTO.shared.clsEstadoBase obj_xEdoBase = new TodoApp.DTO.shared.clsEstadoBase { Ok = true, MsgErr = string.Empty };
            //······································································
            if (ModelState.IsValid)
            {
                //······································································
                var lst_xResultado = _serviceData.mtd_ObtenerTodos(out obj_xEdoBase);
                //······································································
                if (obj_xEdoBase.Ok)
                    obj_xResultado = Results.Ok(lst_xResultado);
                else
                    obj_xResultado = Results.Problem(obj_xEdoBase.MsgErr, statusCode: 500);
                //······································································
            }
            else
            {
                obj_xResultado = Results.BadRequest(ModelState);
            }//fin if
            //······································································
            return obj_xResultado;
            //······································································
        }//fin mtd_ObtenerTodos

        [HttpGet("{pId}")]
        public IResult mtd_ObtenerPorId(int pId)
        {
            //······································································
            IResult obj_xResultado = Results.BadRequest();
            TodoApp.DTO.shared.clsEstadoBase obj_xEdoBase = new TodoApp.DTO.shared.clsEstadoBase { Ok = true, MsgErr = string.Empty };
            //······································································
            if ((pId != null) && (pId > 0))
            {
                //······································································
                var lst_xResultado = _serviceData.mtd_ObtenerPorId(out obj_xEdoBase, pId);
                //······································································
                if (obj_xEdoBase.Ok)
                {
                    //······································································
                    if (lst_xResultado.Any())
                        obj_xResultado = Results.Ok(lst_xResultado);
                    else
                        obj_xResultado = Results.NotFound();
                    //······································································
                }
                else
                {
                    obj_xResultado = Results.Problem(obj_xEdoBase.MsgErr, statusCode: 500);
                }
                //······································································
            }
            else
            {
                obj_xResultado = Results.BadRequest(ModelState);
            }//fin if (ModelState.IsValid)
            //······································································
            return obj_xResultado;
            //······································································
        }//fin mtd_ObtenerPorId

        [HttpGet("{pId}/actividad")]
        public IResult mtd_ObtenerPorIdActividad(int pId)
        {
            //······································································
            IResult obj_xResultado = Results.BadRequest();
            TodoApp.DTO.shared.clsEstadoBase obj_xEdoBase = new TodoApp.DTO.shared.clsEstadoBase { Ok = true, MsgErr = string.Empty };
            //······································································
            if ((pId != null) && (pId > 0))
            {
                //······································································
                var lst_xResultado = _serviceData.mtd_ObtenerPorIdActividad(out obj_xEdoBase, pId);
                //······································································
                if (obj_xEdoBase.Ok)
                {
                    //······································································
                    if (lst_xResultado.Any())
                        obj_xResultado = Results.Ok(lst_xResultado);
                    else
                        obj_xResultado = Results.NotFound();
                    //······································································
                }
                else
                {
                    obj_xResultado = Results.Problem(obj_xEdoBase.MsgErr, statusCode: 500);
                }
                //······································································
            }
            else
            {
                obj_xResultado = Results.BadRequest(ModelState);
            }//fin if (ModelState.IsValid)
            //······································································
            return obj_xResultado;
            //······································································
        }//fin mtd_ObtenerPorIdActividad

        [HttpPost]
        public IResult mtd_Crear([FromBody] Models.Tareas pDatos)
        {
            //······································································
            IResult obj_xResultado = Results.BadRequest();
            TodoApp.DTO.shared.clsEstadoBase obj_xEdoBase = new TodoApp.DTO.shared.clsEstadoBase { Ok = true, MsgErr = string.Empty };
            //······································································
            if (ModelState.IsValid)
            {
                //······································································
                _serviceData.mtd_Crear(out obj_xEdoBase, pDatos);
                //······································································
                if (obj_xEdoBase.Ok)
                    obj_xResultado = Results.Ok();
                else
                    obj_xResultado = Results.Problem(obj_xEdoBase.MsgErr, statusCode: 500);
                //······································································
            }
            else
            {
                obj_xResultado = Results.BadRequest(ModelState);
            }//fin if (ModelState.IsValid)
            //······································································
            return obj_xResultado;
            //······································································
        }//fin mtd_Crear

        [HttpPut]
        public IResult mtd_Actualizar([FromBody] Models.Tareas pDatos)
        {
            //······································································
            IResult obj_xResultado = Results.BadRequest();
            TodoApp.DTO.shared.clsEstadoBase obj_xEdoBase = new TodoApp.DTO.shared.clsEstadoBase { Ok = true, MsgErr = string.Empty };
            //······································································
            if (ModelState.IsValid)
            {
                //······································································
                _serviceData.mtd_Actualizar(out obj_xEdoBase, pDatos);
                //······································································
                if (obj_xEdoBase.Ok)
                    obj_xResultado = Results.Ok();
                else
                    obj_xResultado = Results.Problem(obj_xEdoBase.MsgErr, statusCode: 500);
                //······································································
            }
            else
            {
                obj_xResultado = Results.BadRequest(ModelState);
            }//fin if (ModelState.IsValid)
            //······································································
            return obj_xResultado;
            //······································································
        }//fin mtd_Actualizar

        [HttpDelete("{pId}")]
        public IResult mtd_Eliminar(int pId)
        {
            //······································································
            IResult obj_xResultado = Results.BadRequest();
            TodoApp.DTO.shared.clsEstadoBase obj_xEdoBase = new TodoApp.DTO.shared.clsEstadoBase { Ok = true, MsgErr = string.Empty };
            //······································································
            if ((pId != null) && (pId > 0))
            {
                //······································································
                _serviceData.mtd_Eliminar(out obj_xEdoBase, pId);
                //······································································
                if (obj_xEdoBase.Ok)
                    obj_xResultado = Results.Ok();
                else
                    obj_xResultado = Results.Problem(obj_xEdoBase.MsgErr, statusCode: 500);
                //······································································
            }
            else
            {
                obj_xResultado = Results.BadRequest(ModelState);
            }//fin if (ModelState.IsValid)
            //······································································
            return obj_xResultado;
            //······································································
        }//fin mtd_Eliminar

    }//fin TareasController

}//fin TodoApp.API.Controllers