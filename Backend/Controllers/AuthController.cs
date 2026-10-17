using System;
using System.Linq;
using System.Threading.Tasks;
using Backend.Data;
using Backend.Models;
using Backend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly BeeMartDbContext _context;

        public AuthController(BeeMartDbContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new LoginResponse
                {
                    Success = false,
                    Message = "Username dan Password wajib diisi."
                });
            }

            var user = await _context.MsUsers
                .FirstOrDefaultAsync(u => u.Username == request.Username && u.Stsrc);

            if (user == null)
            {
                return BadRequest(new LoginResponse
                {
                    Success = false,
                    Message = "Invalid login"
                });
            }

            // Validate Role
            // In the UI dropdown: "Admin" or "Kasir" (value: "Cashier")
            var expectedRole = request.Role;
            if (expectedRole.Equals("Kasir", StringComparison.OrdinalIgnoreCase))
                expectedRole = "Cashier";

            if (!user.Role.Equals(expectedRole, StringComparison.OrdinalIgnoreCase) &&
                !user.Role.Equals(request.Role, StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new LoginResponse
                {
                    Success = false,
                    Message = "Invalid login"
                });
            }

            // Verify Password Hash
            if (!PasswordHasher.VerifyPassword(request.Password, user.PasswordHash))
            {
                return BadRequest(new LoginResponse
                {
                    Success = false,
                    Message = "Invalid login"
                });
            }

            return Ok(new LoginResponse
            {
                Success = true,
                Message = "Login berhasil",
                User = new UserDto
                {
                    IdUser = user.IdUser,
                    Username = user.Username,
                    FullName = user.FullName,
                    Role = user.Role
                }
            });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) ||
                string.IsNullOrWhiteSpace(request.FullName) ||
                string.IsNullOrWhiteSpace(request.Password) ||
                string.IsNullOrWhiteSpace(request.RePassword))
            {
                return BadRequest(new RegisterResponse
                {
                    Success = false,
                    Message = "Semua field wajib diisi."
                });
            }

            if (request.Password != request.RePassword)
            {
                return BadRequest(new RegisterResponse
                {
                    Success = false,
                    Message = "Password dan Re-Password tidak cocok."
                });
            }

            var exists = await _context.MsUsers
                .AnyAsync(u => u.Username.ToLower() == request.Username.ToLower());

            if (exists)
            {
                return BadRequest(new RegisterResponse
                {
                    Success = false,
                    Message = "username has already exists"
                });
            }

            // Generate unique 5-digit IdUser
            var rand = new Random();
            string newIdUser;
            do
            {
                newIdUser = rand.Next(10000, 99999).ToString();
            } while (await _context.MsUsers.AnyAsync(u => u.IdUser == newIdUser));

            var role = request.Role;
            if (role.Equals("Kasir", StringComparison.OrdinalIgnoreCase))
                role = "Cashier";

            var newUser = new MsUser
            {
                IdUser = newIdUser,
                Username = request.Username.Trim(),
                FullName = request.FullName.Trim(),
                PasswordHash = PasswordHasher.HashPassword(request.Password),
                Role = role,
                Stsrc = true,
                Datein = DateTime.UtcNow,
                Userin = "SYSTEM"
            };

            _context.MsUsers.Add(newUser);
            await _context.SaveChangesAsync();

            return Ok(new RegisterResponse
            {
                Success = true,
                Message = "Registrasi akun berhasil.",
                User = new UserDto
                {
                    IdUser = newUser.IdUser,
                    Username = newUser.Username,
                    FullName = newUser.FullName,
                    Role = newUser.Role
                }
            });
        }
    }
}
