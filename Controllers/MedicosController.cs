using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TurnosEmer.Models;
using TurnosEmer.Servicios;

namespace TurnosEmer.Controllers
{
    public class MedicosController : Controller
    {
        private readonly IRepositorioMedicos repositorioMedicos;
        private readonly IServicioUsuarios servicioUsuarios;
        private readonly IRepositorioTurnos repositorioTurnos;
        private readonly ApplicationDbContext context;

        public MedicosController(IRepositorioMedicos repositorioMedicos, IServicioUsuarios servicioUsuarios, IRepositorioTurnos repositorioTurnos, ApplicationDbContext context)
        {
            this.repositorioMedicos = repositorioMedicos;
            this.servicioUsuarios = servicioUsuarios;
            this.repositorioTurnos = repositorioTurnos;
            this.context = context;
        }


        //Listado de Medicos
        [Authorize(Roles = Constantes.RolSecretaria + "," + Constantes.RolAdmin)]
        public async Task<IActionResult> Index()
        {
            //var usuarioId = servicioUsuarios.ObtenerUsuarioId();
            var medicos = await repositorioMedicos.Obtener();
            return View(medicos);
        }


        //public async Task<IActionResult> DetalleMedico()
        //{
            
        //    //var buscarIdUsuario = await context.Users.Select(u => u.Id).FirstOrDefaultAsync();

        //    //var medico = await repositorioMedicos.ObtenerIdMedico(buscarIdUsuario);

        //    var claims = User.Claims.ToList();
        //    var buscarIdUsuario = claims.Where(x => x.Type == ClaimTypes.NameIdentifier).FirstOrDefault();          

        //    var medico = await repositorioMedicos.ObtenerIdMedico(buscarIdUsuario.Value);

        //    if (medico is null)
        //    {
        //        return RedirectToAction("NoEncontrado", "Home");
        //    }
        //    return View(medico);
        //}
       


        //Obtiene los turnos de los medicos
        public async Task<IActionResult> Detalle(int id, int mes, int ano)
        {
            //var usuarioId = servicioUsuarios.ObtenerUsuarioId();
            if (id <= 0)
            {
                var claims = User.Claims.ToList();
                var buscarIdUsuario = claims.Where(x => x.Type == ClaimTypes.NameIdentifier).FirstOrDefault();                
                
                id = await repositorioMedicos.ObtenerIdMedico(buscarIdUsuario.Value);

            }            

            var medico = await repositorioMedicos.ObtenerPorId(id);           

            if (medico is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            DateTime fechaInicio;
            DateTime fechaFin;

            if (mes <= 0 || mes > 12 || ano <= 1900)
            {
                var hoy = DateTime.Today;
                fechaInicio = new DateTime(hoy.Year, hoy.Month, 1);
            }
            else
            {
                fechaInicio = new DateTime(ano,mes,1);
            }

            //fechaFin = fechaInicio.AddMonths(1).AddDays(-1);
            fechaFin = fechaInicio.AddMonths(1).AddDays(0);

            var obtenerTurnosPorMedico = new ObtenerTurnosPorMedico()
            {
                MedicoId = id,
                //MedicoId = id,
                //UsuarioId = usuarioId,
                FechaInicio = fechaInicio,
                FechaFin = fechaFin
            };

            var turnos = await repositorioTurnos.ObtenerPorMedicoId(obtenerTurnosPorMedico);

            var modelo = new ReporteTurnosDetallados();
            ViewBag.Medico = medico.Apellido;
            ViewBag.MedicoId = id;

            var turnosPorFecha = turnos.OrderBy(x => x.FechaAsignada)
                .GroupBy(x => x.FechaAsignada)
                .Select(grupo => new ReporteTurnosDetallados.TurnosPorFecha()
                {
                    FechaTurno = grupo.Key, 
                    Turnos = grupo.AsEnumerable()
                });

            modelo.TurnosAgrupados = turnosPorFecha;
            modelo.FechaInicio = fechaInicio;
            modelo.FechaFin = fechaFin;

            ViewBag.mesAnterior = fechaInicio.AddMonths(-1).Month;
            ViewBag.anoAnterior = fechaInicio.AddMonths(-1).Year;
            ViewBag.mesPosterior = fechaInicio.AddMonths(1).Month;
            ViewBag.anoPosterior = fechaInicio.AddMonths(1).Year;
            ViewBag.urlRetorno = HttpContext.Request.Path + HttpContext.Request.QueryString;

            return View(modelo);

        }




        //Alta Medico trae Datos al cliente
        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }

        //Alta de Medico envio de datos al servidor
        [HttpPost]
        public async Task<IActionResult> Crear(Medico medico)
        {
            if (!ModelState.IsValid)
            {
                return View(medico);
            }

            var usuarioId = servicioUsuarios.ObtenerUsuarioId();
           // medico.UsuarioId = usuarioId;
            medico.Estado = 1;
            await repositorioMedicos.Crear(medico);
            return RedirectToAction("Index");
        }


        //Edicion Medico trae Datos al cliente
        public async Task<IActionResult> Editar(int id)
        {
            //var usuarioId = servicioUsuarios.ObtenerUsuarioId();
            var medico = await repositorioMedicos.ObtenerPorId(id);

            if(medico is null)
            {
                return RedirectToAction("No Encontrado", "Home");
            }
             
            return View(medico);
        }

        //Edicion de Medico envio de datos al servidor
        [HttpPost]
        public async Task<IActionResult> Editar(Medico medicoEditar )
        {
            //var usuarioId = servicioUsuarios.ObtenerUsuarioId();
            var medico = await repositorioMedicos.ObtenerPorId(medicoEditar.Id);

            if(medico is null)
            {
                RedirectToAction("No Encontrado", "Home");
            }

           // medicoEditar.UsuarioId = usuarioId;
            await repositorioMedicos.Actualizar(medicoEditar);
            return RedirectToAction("Index");
        }

        //Borrado Medico trae Datos al cliente
        public async Task<IActionResult> Borrar(int id)
        {
            //var usuarioId = servicioUsuarios.ObtenerUsuarioId();
            var medico = await repositorioMedicos.ObtenerPorId(id);

            if (medico is null)
            {
                return RedirectToAction("No Encontrado", "Home");
            }

            return View(medico);
        }

        //Borado de Medico envio de datos al servidor
        [HttpPost]
        public async Task<IActionResult> BorrarMedico(int id)
        {
            //var usuarioId = servicioUsuarios.ObtenerUsuarioId();
            var medico = await repositorioMedicos.ObtenerPorId(id);

            if (medico is null)
            {
                RedirectToAction("No Encontrado", "Home");
            }
           
            await repositorioMedicos.Borrar(id);
            return RedirectToAction("Index");
        }


        public async Task<IActionResult> DetalleTurnosPorMedico(int id, int mes, int ano)
        {
            //var usuarioId = servicioUsuarios.ObtenerUsuarioId();
            var medico = await repositorioMedicos.ObtenerPorId(id);

            if (medico is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            DateTime fechaInicio;
            DateTime fechaFin;

            if (mes <= 0 || mes > 12 || ano <= 1900)
            {
                var hoy = DateTime.Today;
                fechaInicio = new DateTime(hoy.Year, hoy.Month, 1);
            }
            else
            {
                fechaInicio = new DateTime(ano, mes, 1);
            }

            fechaFin = fechaInicio.AddMonths(1).AddDays(-1);

            var obtenerTurnosPorMedico = new ObtenerTurnosPorMedico()
            {
                MedicoId = id,
                //UsuarioId = usuarioId,
                FechaInicio = fechaInicio,
                FechaFin = fechaFin
            };

            var turnos = await repositorioTurnos.ObtenerPorMedicoId(obtenerTurnosPorMedico);

            var modelo = new ReporteTurnosDetallados();
            ViewBag.Medico = medico.Apellido;

            var turnosPorFecha = turnos.OrderBy(x => x.FechaAsignada)
                .GroupBy(x => x.FechaAsignada)
                .Select(grupo => new ReporteTurnosDetallados.TurnosPorFecha()
                {
                    FechaTurno = grupo.Key,
                    Turnos = grupo.AsEnumerable()
                });

            modelo.TurnosAgrupados = turnosPorFecha;
            modelo.FechaInicio = fechaInicio;
            modelo.FechaFin = fechaFin;

            ViewBag.mesAnterior = fechaInicio.AddMonths(-1).Month;
            ViewBag.anoAnterior = fechaInicio.AddMonths(-1).Year;
            ViewBag.mesPosterior = fechaInicio.AddMonths(1).Month;
            ViewBag.anoPosterior = fechaInicio.AddMonths(1).Year;
            ViewBag.urlRetorno = HttpContext.Request.Path + HttpContext.Request.QueryString;

            return View(modelo);
        }


        //Vista Calendario
        public IActionResult CalendarioMedico()
        {
            return View();
        }

        //Turnos que se veran en el CALENDARIO
        public async Task<JsonResult> ObtenerTurnosCalendarioPorMedico(DateTime start, DateTime end)
        {

            //var usuarioId = servicioUsuarios.ObtenerUsuarioId();
            var medicoId = await repositorioMedicos.ObtenerIdMedico(User.FindFirstValue(ClaimTypes.NameIdentifier));

          
            var turnos = await repositorioTurnos.ObtenerPorMedicoId(
                new ObtenerTurnosPorMedico
                {
                    MedicoId = medicoId,
                    FechaInicio = start,
                    FechaFin = end

                });

            var eventosCalendario = turnos.Select(turno => new EventoCalendario()
            {
                Title = turno.FechaAsignada.ToString("t") + "hs " + turno.Paciente.ToString(),

                Start = turno.FechaAsignada.ToString("yyyy-MM-dd"),
                End = turno.FechaAsignada.ToString("yyyy-MM-dd"),
                Color = (turno.FechaAsignada < DateTime.Now) ? "red" : null

            });

            return Json(eventosCalendario);
        }

        //Trae turnos de un dia del Calendario
        public async Task<JsonResult> ObtenerTurnosPorFechaCalendarioMedico(DateTime fecha) 
        {               
            var medicoId = await repositorioMedicos.ObtenerIdMedico(User.FindFirstValue(ClaimTypes.NameIdentifier));            

            var turnos = await repositorioTurnos.ObtenerPorMedicoId(
                new ObtenerTurnosPorMedico
                {
                    MedicoId = medicoId,
                    FechaInicio = fecha,
                    FechaFin = fecha.AddDays(1)
                });

            return Json(turnos);
        }
    }
}
