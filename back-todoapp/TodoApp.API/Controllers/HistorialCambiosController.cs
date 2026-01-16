using Microsoft.AspNetCore.Mvc;
using TodoApp.API.DataServices;

namespace TodoApp.API.Controllers
{
    [Route(ApiRoutes.v1.Historial)]
    [ApiController]
    public class HistorialCambiosController : Controller
    {
        private readonly clsDataServices.iHistorialCambios _serviceData;
        public HistorialCambiosController(clsDataServices.iHistorialCambios serviceData)
        {
            _serviceData = serviceData;
        }

        [HttpGet("{pId}")]
        public IResult mtd_ObtenerPorIdTarea(int pId)
        {
            //······································································
            IResult obj_xResultado = Results.BadRequest();
            TodoApp.DTO.shared.clsEstadoBase obj_xEdoBase = new TodoApp.DTO.shared.clsEstadoBase { Ok = true, MsgErr = string.Empty };
            //······································································
            if ((pId != null) && (pId > 0))
            {
                //······································································
                var lst_xResultado = _serviceData.mtd_ObtenerPorIdTarea(out obj_xEdoBase, pId);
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
        }//fin mtd_ObtenerPorIdTarea

    }//fin HistorialCambiosController

}//fin TodoApp.API.Controllers
