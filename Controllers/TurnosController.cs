using System.Data;
using System.Reflection.Metadata;
using System.Security.Claims;
using AutoMapper;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TurnosEmer.Models;
using TurnosEmer.Servicios;
//using System.Globalization;
//using System.Threading;

namespace TurnosEmer.Controllers
{
    public class TurnosController : Controller
    {
        //private readonly IServicioUsuarios servicioUsuarios;
        private readonly IRepositorioPacientes repositorioPacientes;
        private readonly IRepositorioMedicos repositorioMedicos;
        private readonly IRepositorioTurnos repositorioTurnos;
        private readonly IMapper mapper;

        public TurnosController(/*IServicioUsuarios servicioUsuarios, */IRepositorioPacientes repositorioPacientes, 
                                IRepositorioMedicos repositorioMedicos, IRepositorioTurnos repositorioTurnos,
                                IMapper mapper)
        {
           // this.servicioUsuarios = servicioUsuarios;
            this.repositorioPacientes = repositorioPacientes;
            this.repositorioMedicos = repositorioMedicos;
            this.repositorioTurnos = repositorioTurnos;
            this.mapper = mapper;
        }

        //Alta de Turno GET
        public async Task<IActionResult> Crear()
        {          

            var modelo = new TurnoCreacionViewModel();
            modelo.Medicos = await ObtenerMedicos();
            modelo.Pacientes = await ObtenerPacientes();
            
            return View(modelo);
        }

        //Alta de Turno GET segun paciente
        public async Task<IActionResult> CrearTurnoPacienteSearch(int id)
        {
            var modelo = new TurnoCreacionPacienteId();
            modelo.Medicos = await ObtenerMedicos();
           // modelo.Pacientes = await ObtenerPacientes();
            modelo.PacienteEncontrado = await repositorioPacientes.ObtenerPorId(id);
            

            return View(modelo);
        }
        

        //Listado de turnos totales
        public async Task<IActionResult> Index(int mes, int ano, bool verTodosTurnos/*, PaginacionViewModel paginacionViewModel*/) //PAGINACION
        {        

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

            //fechaFin = fechaInicio.AddMonths(1).AddDays(-1);
            fechaFin = fechaInicio.AddMonths(1).AddDays(0);

            var parametro = new ParametroObtenerTurnosPorUsuario()
            {                
                FechaInicio = fechaInicio,
                FechaFin = fechaFin
            };

            var turnos = await repositorioTurnos.ObtenerPorUsuarioId(parametro/*, paginacionViewModel*/);            
           
            var modelo = new ReporteTurnosDetallados();

            modelo.VerTodosTurnos = verTodosTurnos; //ver todos los turnos incluso los pasados------------------------------------------------------------

            //Agrupar los turnos por fecha
            if (!modelo.VerTodosTurnos)  //ver todos los turnos incluso los pasados------------------------------------------------------------
            {
                var turnosPorFecha = turnos.OrderBy(x => x.FechaAsignada)
                .GroupBy(x => x.FechaAsignada)
                .Select(grupo => new ReporteTurnosDetallados.TurnosPorFecha()
                {
                    FechaTurno = grupo.Key,//el key es el valor que usamos para representar el groupBy, es FechaAsignada
                    Turnos = grupo.AsEnumerable() //Turnos es igual a Enumerable, los turnos perteniciente a esa fechaAsignada
                });

                modelo.TurnosAgrupados = turnosPorFecha;
            }else
            {
                //para listar turnos con fecha actual. los turnos viejos no se van a listar---------------------------------------------------------------------------------------

                var turnosPorFechaActual = turnos.Where(x => x.FechaAsignada > DateTime.Now)
                   .GroupBy(x => x.FechaAsignada)
                   .Select(grupo => new ReporteTurnosDetallados.TurnosPorFecha()
                   {
                       FechaTurno = grupo.Key,//el key es el valor que usamos para representar el groupBy, es FechaAsignada
                       Turnos = grupo.AsEnumerable() //Turnos es igual a Enumerable, los turnos perteniciente a esa fechaAsignada
                   });

                modelo.TurnosAgrupados = turnosPorFechaActual;
            }
            
            /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            
            modelo.FechaInicio = fechaInicio;
            modelo.FechaFin = fechaFin;

         //   var totalTurnosPorMes = await repositorioTurnos.Contar(fechaInicio, fechaFin); //CAntidad de turnos por mes Paginacion
            
          //  modelo.CantidadTotalRecords = totalTurnosPorMes;
           // modelo.RecordsPorPagina = paginacionViewModel.RecordsPorPagina;
           // modelo.Pagina = paginacionViewModel.Pagina;           

            ViewBag.mesAnterior = fechaInicio.AddMonths(-1).Month;
            ViewBag.anoAnterior = fechaInicio.AddMonths(-1).Year;
            ViewBag.mesPosterior = fechaInicio.AddMonths(1).Month;
            ViewBag.anoPosterior = fechaInicio.AddMonths(1).Year;
            ViewBag.urlRetorno = HttpContext.Request.Path + HttpContext.Request.QueryString;

            return View(modelo);
        }


        //Alta turno, envio de datos
        [HttpPost]
        public async Task<IActionResult> Crear(TurnoCreacionViewModel modelo)
        {            

            if(!ModelState.IsValid)
            {
                modelo.Medicos = await ObtenerMedicos();
                modelo.Pacientes = await ObtenerPacientes();
                return View(modelo);
            }                      
            ///revisaaaaaaaaaaaaar
            var paciente = await repositorioPacientes.ObtenerPorId(modelo.PacienteId);
            if (paciente is null)
            {
                modelo.Medicos = await ObtenerMedicos();
                modelo.Pacientes = await ObtenerPacientes();

                ViewBag.Paciente = "Elija un paciente";
                return View(modelo);
                //return RedirectToAction("NoEncontrado", "Home");
            }
            ///revisarrrrrrrrrrr
            ///
            ///revisaaaaaaaaaaaaar
            var medico = await repositorioMedicos.ObtenerPorId(modelo.MedicoId);
            if (medico is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }
            ///revisarrrrrrrrrrr

            var yaExisteTurno = await repositorioTurnos.Existe(modelo.MedicoId, modelo.FechaAsignada);//Verrrr
            if(yaExisteTurno)
            {
                ModelState.AddModelError(nameof(modelo.FechaAsignada), $"La fecha {modelo.FechaAsignada} ya esta asignada.");
                modelo.Medicos = await ObtenerMedicos();
                modelo.Pacientes = await ObtenerPacientes();
                return View(modelo);
            }
             

            await repositorioTurnos.Crear(modelo);
            return RedirectToAction("Index");

        }


        //public async Task<IActionResult> CrearPacienteSearch(TurnoCreacionPacienteId modelo)

        //Alta turno Paciente Search, envio de datos
        [HttpPost]
        public async Task<IActionResult> CrearTurnoPacienteSearch(TurnoCreacionPacienteId modelo)
        {
            ////si la entrada no es valida
            //if (!ModelState.IsValid)
            //{
            //    modelo.Medicos = await ObtenerMedicos();
            //    modelo.PacienteEncontrado = await repositorioPacientes.ObtenerPorId(modelo.PacienteId);
            //    return View(modelo);
            //}

            modelo.PacienteId = modelo.PacienteEncontrado.Id;

            var medico = await repositorioMedicos.ObtenerPorId(modelo.MedicoId);
            if (medico is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            //verificar si el turno ya existe
            var yaExisteTurno = await repositorioTurnos.Existe(modelo.MedicoId, modelo.FechaAsignada);//Verrrr 
            if (yaExisteTurno)
            {
                ModelState.AddModelError(nameof(modelo.FechaAsignada), $"La fecha {modelo.FechaAsignada} ya esta asignada.");
                modelo.Medicos = await ObtenerMedicos();
                modelo.PacienteEncontrado = await repositorioPacientes.ObtenerPorId(modelo.PacienteId);

                return View(modelo);
            }

            await repositorioTurnos.Crear(modelo);
            return RedirectToAction("Index");

        }

        //Edicion de turnos GET
        [HttpGet]
        public async Task<IActionResult> Editar(int id, string urlRetorno = null)
        {            
            var turno = await repositorioTurnos.ObtenerPorId(id);

            if(turno is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            var modelo = mapper.Map<TurnoActualizacionViewModel>(turno);

            modelo.MedicoAnteriorId = turno.MedicoId;
            modelo.PacienteAnteriorId = turno.PacienteId;

            modelo.Pacientes = await ObtenerPacientes();
            modelo.Medicos = await ObtenerMedicos();
            modelo.UrlRetorno = urlRetorno;

            modelo.TurnoBorrado = turno.Borrado;

            return View(modelo);

        }

        //Edicion de turnos POST
        [HttpPost]
        public async Task<IActionResult> Editar(TurnoActualizacionViewModel modelo)
        {           

            if(!ModelState.IsValid)
            {
                modelo.Pacientes = await ObtenerPacientes();
                modelo.Medicos = await ObtenerMedicos();
                return View(modelo);
            }            

            var turno = mapper.Map<Turno>(modelo);

            await repositorioTurnos.Actualizar(turno);

            if(string.IsNullOrEmpty(modelo.UrlRetorno))
            {
                return RedirectToAction("Index");
            }
            else
            {
                return LocalRedirect(modelo.UrlRetorno);
            }            
        }

        //Borrar turno GET
        [HttpGet]
        public async Task<IActionResult> Borrar(int id, string urlRetorno = null)
        {
           // var usuarioId = servicioUsuarios.ObtenerUsuarioId();
            var turno = await repositorioTurnos.ObtenerPorId(id);

            if (turno is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            var modelo = mapper.Map<TurnoActualizacionViewModel>(turno);

            modelo.MedicoAnteriorId = turno.MedicoId;
            modelo.PacienteAnteriorId = turno.PacienteId;

            modelo.Pacientes = await ObtenerPacientes();
            modelo.Medicos = await ObtenerMedicos();
            modelo.UrlRetorno = urlRetorno;

            modelo.TurnoBorrado = turno.Borrado;

            return View(modelo);

        }


        //Borrar Turno POST
        [HttpPost]
        public async Task<IActionResult> Borrar(TurnoActualizacionViewModel modelo)
        {
            //var usuarioId = servicioUsuarios.ObtenerUsuarioId();

            var turno = await repositorioTurnos.ObtenerPorId(modelo.Id);

            if(turno is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            await repositorioTurnos.Borrar(modelo.Id);

            if (string.IsNullOrEmpty(modelo.UrlRetorno))
            {
                return RedirectToAction("Index");
            }
            else
            {
                return LocalRedirect(modelo.UrlRetorno);
            }
            
        }

        //Vista Calendario
        public IActionResult Calendario()
        {
            return View(); 
        }

        //Turnos que se veran en el CALENDARIO
        public async Task<JsonResult> ObtenerTurnosCalendario(DateTime start, DateTime end/*, PaginacionViewModel paginacionViewModel*/)///PAGINACION
        {

            //var usuarioId = servicioUsuarios.ObtenerUsuarioId();

            var turnos = await repositorioTurnos.ObtenerPorUsuarioId(
                new ParametroObtenerTurnosPorUsuario
                { 
                   // UsuarioId = usuarioId,
                    FechaInicio = start,
                    FechaFin = end

                }/*, paginacionViewModel*/);

            var eventosCalendario = turnos.Select(turno => new EventoCalendario()
            {
                Title = turno.FechaAsignada.ToString("t")+"hs "+ turno.Paciente.ToString(),
               
                Start = turno.FechaAsignada.ToString("yyyy-MM-dd"),
                End = turno.FechaAsignada.ToString("yyyy-MM-dd"),
                Color = (turno.FechaAsignada < DateTime.Now) ? "red" : null

            });

            return Json(eventosCalendario);
        }

        //Trae turnos de un dia del Calendario
        public async Task<JsonResult> ObtenerTurnosPorFechaCalendario(DateTime fecha/*, PaginacionViewModel paginacionViewModel*/) //PAGINACION
        {
            //var usuarioId = servicioUsuarios.ObtenerUsuarioId();   

            var turnos = await repositorioTurnos.ObtenerPorUsuarioId(
                new ParametroObtenerTurnosPorUsuario
                {
                   // UsuarioId = usuarioId,
                    FechaInicio = fecha,
                    FechaFin = fecha.AddDays(1)
                }/*, paginacionViewModel*/);            
             return Json(turnos);
        }


        //Verificar si el turno ya esta asignado
        [HttpGet]
        public async Task<IActionResult> VerificarExisteTurno(int medicoId, DateTime fechaAsignada/*, int id*/)
        {

            var yaExisteTurno = await repositorioTurnos.Existe(medicoId, fechaAsignada/*, id*/);

            if (yaExisteTurno)
            {
                return Json($"El turno {fechaAsignada} ya esta asignado");
            }
            return Json(true);
        }


        [HttpPost]
        public async Task<IActionResult> ObtenerPaciente([FromBody] int PacienteId)
        {
            var paciente = await repositorioPacientes.ObtenerPorId(PacienteId);

            return Ok(paciente);
        }




        //public IActionResult ExcelReporte()
        //{
        //    return View();
        //}


        //Exportar los turnos a un excel por dia actual
        [HttpGet]
        public async Task<FileResult> ExportarExcelPorDia(int mes, int ano, int id)
        {
            var fechaInicio = new DateTime(ano, mes, 1);
            var fechaFin = fechaInicio.AddMonths(1).AddDays(-1);

            var horaInicio = DateTime.Today.AddHours(7);
            var horaFin = DateTime.Today.AddHours(22);           

            var turnos = repositorioTurnos.ObtenerPorMedicoId(new ObtenerTurnosPorMedico
            {
                MedicoId = id,
                FechaInicio = horaInicio,
                FechaFin = horaFin
            });

            //var nombreArchivo = $"Turnos Asignados - {fechaInicio.ToString("MMM yyy")}.xlsx";
            var nombreArchivo = $"Turnos Asignados - {horaInicio.ToString("d ddd MM yy")}.xlsx";

            return GenerarExcel(nombreArchivo, await turnos);
        }

        //Exportar los turnos a un excel por Mes
        [HttpGet]
        public async Task<FileResult> ExportarExcelPorMes(int mes, int ano, int id)
        {
            var fechaInicio = new DateTime(ano, mes, 1);
            var fechaFin = fechaInicio.AddMonths(1).AddDays(-1);

            var turnos = repositorioTurnos.ObtenerPorMedicoId(new ObtenerTurnosPorMedico
            {
                MedicoId = id,
                FechaInicio = fechaInicio,
                FechaFin = fechaFin
            });

            var nombreArchivo = $"Turnos Asignados - {fechaInicio.ToString("MMM yyy")}.xlsx";           

            return GenerarExcel(nombreArchivo, await turnos);
        }


        //Metodos Privados

        //Generar Excel para reporte de turnos de dia y mes
        private FileResult GenerarExcel(string nombreArchivo, IEnumerable<Turno> turnos)
        {
            var nroOrden = 1; //Contador para el numero de orden
            DataTable dataTable = new DataTable("Turnos");
            dataTable.Columns.AddRange(new DataColumn[] {
                new DataColumn("Nurmero Orden"),
                new DataColumn("Fecha Asignada"),
                new DataColumn("hora Asignada"),
                new DataColumn("Medico"),
                new DataColumn("Nombre"),
                new DataColumn("Apellido"),
                new DataColumn("Obra Social"),
                new DataColumn("Afiliado"),
                new DataColumn("Consulta Practica"),
                new DataColumn("Coseguro"),
                new DataColumn("Observacion"),


            });

            foreach (var turno in turnos)
            {
                dataTable.Rows.Add(
                    nroOrden++,
                    //turno.FechaAsignada.ToString("g"),
                    turno.FechaAsignada.ToString("d"),
                    turno.FechaAsignada.ToString("t"),
                    turno.Medico,
                    turno.PacienteNombre,
                    turno.Paciente,
                    turno.ObraSocial,
                    turno.AfiliadoConvenio,
                    turno.ConsultaPractica,
                    turno.Coseguro,
                    turno.Nota                   
                    
                );
            }

            using (XLWorkbook wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dataTable);
                using (MemoryStream stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", nombreArchivo);
                }
            }
        }

        private async Task<IEnumerable<SelectListItem>> ObtenerMedicos()
        {
            var medicos = await repositorioMedicos.Obtener();
            return medicos.Select(x => new SelectListItem(x.Apellido +", "+ x.Nombre, x.Id.ToString()));  //REVISAR
        }

        private async Task<IEnumerable<SelectListItem>> ObtenerPacientes()
        {
            var pacientes = await repositorioPacientes.Obtener();
            //return pacientes.Select(x => new SelectListItem(x.Apellido, x.Id.ToString()));
            var resultado = pacientes.Select(x => new SelectListItem(x.Apellido + ", " + x.Nombre, x.Id.ToString())).ToList();

            var opcionPorDefecto = new SelectListItem("-- Seleccione un Paciente --", "0", true);
            
            resultado.Insert(0, opcionPorDefecto);

            return resultado;
        }

        

        
    }
}
