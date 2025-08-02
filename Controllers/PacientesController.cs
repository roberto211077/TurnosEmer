using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using TurnosEmer.Models;
using TurnosEmer.Servicios;

namespace TurnosEmer.Controllers
{
    public class PacientesController : Controller
    {
        private readonly IRepositorioPacientes repositorioPacientes;
        

        //Constructor
        public PacientesController(IRepositorioPacientes repositorioPacientes)
        {
            this.repositorioPacientes = repositorioPacientes;
            
        }
        public IActionResult Crear()
        {            

            return View();
        }
       

        //Listado de pacientes
        [Authorize(Roles = Constantes.RolSecretaria + "," + Constantes.RolAdmin)]
        public async Task<IActionResult> Index(string SearchText, PaginacionViewModel paginacionViewModel)
        {
            var pacientes = await repositorioPacientes.ObtenerPaginado(paginacionViewModel);
            var totalPacientes = await repositorioPacientes.ContarPacientes();

            //revisaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa

            if (!string.IsNullOrEmpty(SearchText))
            {
                pacientes = await repositorioPacientes.Obtener();

                pacientes = pacientes.Where(p => p.Apellido.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                                                  p.Nombre.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                                                  p.Dni.ToString().Contains(SearchText));
            }

            //BORRAR CLASE PacienteBuscarViewModel
            //var pacienteBuscarViewModel = new PacienteBuscarViewModel();
            //pacienteBuscarViewModel.Pacientes = pacientes;            
            //pacienteBuscarViewModel.SearchText = SearchText;

            var restpuestaVM = new PaginacionRespuesta<Paciente>
            {
                Elementos = pacientes,
                Pagina = paginacionViewModel.Pagina,
                RecordsPorPagina = paginacionViewModel.RecordsPorPagina,
                CantidadTotalRecords = totalPacientes,
                BaseURL = "/pacientes",
                SearchText = SearchText
            };

            return View(restpuestaVM);
           
        }

        //Alta de paciente
        [HttpPost]
        public async Task<IActionResult> Crear(Paciente paciente)
        {
            if (!ModelState.IsValid)
            {
                return View(paciente);
            }

            var yaExistePaciente = await repositorioPacientes.Existe(paciente.Dni);

            if(yaExistePaciente)
            {
                ModelState.AddModelError(nameof(paciente.Apellido), $"El paciente {paciente.Apellido} ya existe.");
                return View(paciente);
            }

            paciente.Estado = 1;

            await repositorioPacientes.Crear(paciente);

            return RedirectToAction("Index");
        }

        //Editar Paciente
        [HttpGet]
        public async Task<ActionResult> Editar(int id)
        {
            var paciente = await repositorioPacientes.ObtenerPorId(id);

            if(paciente is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            return View(paciente);
        }

        [HttpPost]
        public async Task<ActionResult> Editar(Paciente paciente)
        {
            var pacienteExiste = await repositorioPacientes.ObtenerPorId(paciente.Id);

            if(pacienteExiste is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            await repositorioPacientes.Actualizar(paciente);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Borrar(int id)
        {
            var paciente = await repositorioPacientes.ObtenerPorId(id);

            if(paciente is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            return View(paciente);
        }


        [HttpPost]
        public async Task<IActionResult> BorrarPaciente(int id)
        {
            var paciente = await repositorioPacientes.ObtenerPorId(id);

            if (paciente is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            await repositorioPacientes.Borrar(id);
            return RedirectToAction("Index");

        }

        [HttpGet]
        public async Task<IActionResult> VerificarExistePaciente(int dni, int id)
        {
            var yaExistePaciente = await repositorioPacientes.Existe(dni, id);

            if(yaExistePaciente)
            {
                return Json($"El paciente ya existe");
            }
            return Json(true);
        }
    }
}
