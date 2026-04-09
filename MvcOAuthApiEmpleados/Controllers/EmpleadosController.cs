using Microsoft.AspNetCore.Mvc;
using MvcOAuthApiEmpleados.Filters;
using MvcOAuthApiEmpleados.Models;
using MvcOAuthApiEmpleados.Services;
using System.Security.Claims;

namespace MvcOAuthApiEmpleados.Controllers
{
    public class EmpleadosController : Controller
    {
        private ServiceEmpleados service;
        public EmpleadosController(ServiceEmpleados service)
        {
            this.service = service;
        }
        [AuthorizeEmpleados]
        public async Task<IActionResult> Index()
        {
            List<Empleado> empleados = await this.service.GetEmpleadosAsync();
            return View(empleados);
        }
        [AuthorizeEmpleados]
        public async Task<IActionResult> Details(int id)
        {
            string token = HttpContext.Session.GetString("TOKEN");
            Empleado empleado = await this.service.FindEmpleado(token, id);
            return View("Details", empleado);

        }
        [AuthorizeEmpleados]
        public async Task<IActionResult> PerfilEmpleado()
        {
            //necesitamos buscar el empleado con su claim y name identifier
            string token = HttpContext.Session.GetString("TOKEN");
            string username = User.Identity.Name;
            string password = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            Empleado empleado = await this.service.GetPerfilAsync(token, username, password);
            return View("Details", empleado);

        }
        [AuthorizeEmpleados]
        public async Task<IActionResult> Perfil()
        {
            string token = HttpContext.Session.GetString("TOKEN");
            string username = User.Identity?.Name;
            string password = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            Empleado empleado = await this.service.GetPerfilAsync(token, username, password);
            return View("Perfil", empleado);
        }
        [AuthorizeEmpleados]
        public async Task<IActionResult> Compis()
        {
            string token = HttpContext.Session.GetString("TOKEN");
            string username = User.Identity?.Name;
            string password = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            List<Empleado> empleados = await this.service.GetCompisAsync(token, username, password);
            return View("Compis", empleados);
        }
        [AuthorizeEmpleados]
        [HttpGet]
        public async Task<IActionResult> EmpleadosOficios()
        {
            string token = HttpContext.Session.GetString("TOKEN");
            List<string> oficios = await this.service.GetOficiosAsync(token);
            ViewData["OFICIOS"] = oficios;
            return View(new List<Empleado>());
        }

        [AuthorizeEmpleados]
        [HttpPost]
        public async Task<IActionResult> EmpleadosOficios(List<string> oficios, string accion)
        {
            string token = HttpContext.Session.GetString("TOKEN");
            oficios ??= new List<string>();
            ViewData["OFICIOS"] = await this.service.GetOficiosAsync(token);

            if (accion?.ToLower() == "update")
            {
                await this.service.UpdateEmpleadosAsync(token, oficios);
                return RedirectToAction("Index");
            }

            List<Empleado> empleados = await this.service.GetEmpleadosOficioAsync(token, oficios);
            return View("EmpleadosOficios", empleados);

        }

    }
}
