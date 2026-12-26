using CookieAuthentication.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Security.Claims;

namespace CookieAuthentication.Controllers
{
    public class AuthController : Controller
    {
        private readonly EmployeeContext db;

        public AuthController(EmployeeContext _db)
        {
            db = _db;
        }


        public IActionResult Signup()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Signup(Employee employee)
        {
            var checkEmp = db.Employees.FirstOrDefault(a => a.Email == employee.Email);
             if(checkEmp == null)
            {
                var hasher = new PasswordHasher<string>();
                string hashPassword = hasher.HashPassword(employee.Email, employee.Password);


                employee.Password = hashPassword;

                db.Employees.Add(employee);
                db.SaveChanges();

                return RedirectToAction("Login");
            }
            else
            {
                ViewBag.msg = "User already registered. Please lgin";
                return View();
            }

        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(Employee employee)
        {
            bool isAuthenticated = false;

            ClaimsIdentity identity = null;

            string controller = "";

            var checkUser = db.Employees.FirstOrDefault(a => a.Email == employee.Email);
            if (checkUser != null)
            {
                var hasher = new PasswordHasher<string>();
                var verifyPass = hasher.VerifyHashedPassword(employee.Email, checkUser.Password, employee.Password);

                if (verifyPass == PasswordVerificationResult.Success && checkUser.RoleId == 2)
                {
                    identity = new ClaimsIdentity(new[]
                    {
                        new Claim(ClaimTypes.Name, checkUser.Username),
                        new Claim(ClaimTypes.Role, "Admin"),
                        new Claim(ClaimTypes.Sid, checkUser.Id.ToString()),


                    }, CookieAuthenticationDefaults.AuthenticationScheme);

                    isAuthenticated = true;
                    controller = "Admin";

                    HttpContext.Session.SetInt32("UserID", checkUser.Id);
                    HttpContext.Session.SetString("UserEmail", checkUser.Email);

                }
                else if (verifyPass == PasswordVerificationResult.Success && checkUser.RoleId == 1)
                {
                    identity = new ClaimsIdentity(new[]
                    {
                        new Claim(ClaimTypes.Name, checkUser.Username),
                        new Claim(ClaimTypes.Role, "User"),
                        new Claim(ClaimTypes.Sid, checkUser.Id.ToString())
                    }, CookieAuthenticationDefaults.AuthenticationScheme);

                    isAuthenticated = true;
                    controller = "Home";
                    HttpContext.Session.SetInt32("UserID", checkUser.Id);
                    HttpContext.Session.SetString("UserEmail", checkUser.Email);
                }
                else
                {
                    ViewBag.msg = "Invalid Credentials";
                    return View();
                }

                if (isAuthenticated)
                {
                    var principal = new ClaimsPrincipal(identity);

                    var login = HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                    return RedirectToAction("Index", controller);
                }

                else
                {
                    ViewBag.msg = "Login Failed";
                    return View();

                }

            }

            else
            {
                ViewBag.msg = "Invalid User";
                return View();
            }


        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("UserID");
            HttpContext.Session.Remove("UserEmail");
            HttpContext.Session.Clear();
            var login = HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Auth");
        }
    }
}
