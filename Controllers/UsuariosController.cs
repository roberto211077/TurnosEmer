using System.ClientModel.Primitives;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TurnosEmer.Migrations;
using TurnosEmer.Models;
using TurnosEmer.Servicios;

namespace TurnosEmer.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly UserManager<IdentityUser> userManager;
        private readonly SignInManager<IdentityUser> signInManager;
        private readonly ApplicationDbContext context;
       // private readonly IRepositorioMedicos repositorioMedicos;

        public UsuariosController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager, ApplicationDbContext context 
                /*IRepositorioMedicos repositorioMedicos*/ )
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.context = context;
            //this.repositorioMedicos = repositorioMedicos;
        }


        [AllowAnonymous]
        public IActionResult Registro()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Registro(RegistroViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var usuario = new IdentityUser { UserName = model.Usuario };

            var resultado = await userManager.CreateAsync(usuario, password: model.Password);

            if (resultado.Succeeded)
            {
                await signInManager.SignInAsync(usuario, isPersistent: true);
                return RedirectToAction("Index", "Home");

            }
            else
            {
                foreach (var error in resultado.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            return View(model);
        }

        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }


        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
                
            }            
            var resultado = await signInManager.PasswordSignInAsync(model.Usuario, model.Password, model.Recuerdame,  lockoutOnFailure: false);

            if (resultado.Succeeded)
            {
                if (User.IsInRole(Constantes.RolMedico))
                {              

                    //return RedirectToAction("DetalleMedico", "Medicos");
                    return RedirectToAction("CalendarioMedico", "Medicos");
                }
                return RedirectToAction("Index", "Home");
            }
            else
            {                
               ModelState.AddModelError(string.Empty, "Error autenticacion");
                return View(model);
            }            
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);
            return RedirectToAction("Index", "Home");
        }


        /// ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////


        [HttpGet]
        [Authorize(Roles = Constantes.RolAdmin)]
        public async Task<IActionResult> Listado(string mensaje = null)
        {
            //var usuarios = await context.Users.ToListAsync();
            var usuarios = await context.Users.Select(u => new UsuarioViewModel
            {
                Id = u.Id,
                Usuario = u.UserName

            }).ToListAsync();

            var modelo = new UsuariosListadoViewModel();

            modelo.Usuarios = usuarios;
            modelo.Mensaje = mensaje;

            return View(modelo);
        }


        [HttpGet]
        [Authorize(Roles = Constantes.RolAdmin)]
        public async Task<IActionResult> RolesUsuario(string usuarioId)
        {
            var usuario = await userManager.FindByIdAsync(usuarioId);

            if (usuario is null)
            {
                return RedirectToAction("NoEncontrado","Home");
            }

            var rolesQueElUsuarioTiene = await userManager.GetRolesAsync(usuario);
            var rolesExitentes = await context.Roles.ToListAsync();

            var rolesDelUsuario = rolesExitentes.Select(x => new UsuarioRolViewModel
            {
                Nombre = x.Name,
                LoTiene = rolesQueElUsuarioTiene.Contains(x.Name!)
            });

            var modelo = new UsuariosRolesUsuariosViewModel
            {
                UsuarioId = usuario.Id,
                Nombre = usuario.UserName,
                Roles = rolesDelUsuario.OrderBy(x => x.Nombre)
            };

            return View(modelo);
        }



        [HttpPost]
        [Authorize(Roles = Constantes.RolAdmin)]
        public async Task<IActionResult> EditarRoles(EditarRolesViewModel modelo)
        {
            var usuario = await userManager.FindByIdAsync(modelo.UsuarioId);

            if (usuario is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            await context.UserRoles.Where(x => x.UserId == usuario.Id).ExecuteDeleteAsync();
            await userManager.AddToRolesAsync(usuario, modelo.RolesSeleccionados);

            var mensaje = $"Los roles de {usuario.NormalizedUserName} han sido editados correctamente";

            return RedirectToAction("Listado", new { mensaje });
        }




        //Hacer Usuario Admin
        //[HttpPost]
        //[Authorize(Roles = Constantes.RolAdmin)]
        //public async Task<IActionResult> HacerAdmin(string usuario)
        //{
        //    var buscarUsuario = await context.Users.Where(u => u.UserName == usuario).FirstOrDefaultAsync();

        //    if(buscarUsuario is null)
        //    {
        //        return NotFound();
        //    }

        //    await userManager.AddToRoleAsync(buscarUsuario, Constantes.RolAdmin);

        //    return RedirectToAction("Listado", routeValues: new { mensaje = "El usuario ha sido promovido a administrador" });
        //}


        //[HttpPost]
        //[Authorize(Roles = Constantes.RolAdmin)]
        //public async Task<IActionResult> RemoverAdmin(string usuario)
        //{
        //    var buscarUsuario = await context.Users.Where(u => u.UserName == usuario).FirstOrDefaultAsync();

        //    if (buscarUsuario is null)
        //    {
        //        return NotFound();
        //    }

        //    await userManager.RemoveFromRoleAsync(buscarUsuario, Constantes.RolAdmin);

        //    return RedirectToAction("Listado", routeValues: new { mensaje = "El usuario ha sido removido" });
        //}


    }
}
