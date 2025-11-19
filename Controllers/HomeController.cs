using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
//Importamos los modelos necesarios
using SistemaEmpleados.Models.ViewModels;
using SistemaEmpleados.Models;

namespace SistemaEmpleados.Controllers
{
    public class HomeController : Controller
    {
        private readonly RegistroEmpleadosContext _DBContext;

        public HomeController(RegistroEmpleadosContext Contexto)
        {
            _DBContext = Contexto;
        }

        public IActionResult Index()
        {
            List<Empleado> ListaEmpleados = _DBContext.Empleados.Include(C => C.oCargo).ToList();
            return View(ListaEmpleados);
        }
        //Metodo para manejar peticiones GET que muestra el formulario de creación y actualizacion de un empleado
        [HttpGet]
        public IActionResult VerEmpleado(int idEmpleado)
        {
            EmpleadoVM oEmpleadoVM = new EmpleadoVM()
            {
                oEmpleado = new Empleado(),
                oListaCargo = _DBContext.Cargos.Select(cargo => new SelectListItem()
                {
                    Text = cargo.NombreCargo,
                    Value = cargo.IdCargo.ToString()
                }).ToList()
            };
            if(idEmpleado != 0)
            {
                oEmpleadoVM.oEmpleado = _DBContext.Empleados.Find(idEmpleado);
            }
            return View(oEmpleadoVM);
        }

        //Metodo que maneja peticiones POST cuando se envía el formulario de creación o actualización de empleado
        [HttpPost]
        public IActionResult CrearEditarEmpleado(EmpleadoVM oEmpleadoVM)
        {
            if (oEmpleadoVM.oEmpleado.IdEmpleado == 0)
            {
                _DBContext.Empleados.Add(oEmpleadoVM.oEmpleado);
            }
            else
            {
                _DBContext.Empleados.Update(oEmpleadoVM.oEmpleado);
            }
            _DBContext.SaveChanges();
            return RedirectToAction("Index", "Home");
        }
        //Metodo que maneja peticiones GET para mostrar un formulario de eliminación del Empleado
        [HttpGet]
        public IActionResult FormularioEliminarEmpleado(int idEmpleado)
        {
            Empleado oEmpleado = _DBContext.Empleados
                .Include(c => c.oCargo)
                .Where(e => e.IdEmpleado == idEmpleado)
                .FirstOrDefault();
            return View(oEmpleado);
        }


        //Metodo que maneja peticiones POST para enviar el formulario de eliminación del Empleado
        public IActionResult EliminarEmpleado(Empleado oEmpleado)
        {
            _DBContext.Empleados.Remove(oEmpleado);
            _DBContext.SaveChanges();
            return RedirectToAction("Index", "Home");
        }
    }
}

