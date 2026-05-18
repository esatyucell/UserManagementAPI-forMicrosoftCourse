using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;
using UserManagementAPI.Validators;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        // Geçici hafızada (In-Memory) kullanıcı listesi tutuyoruz (Veritabanı niyetine)
        private static readonly List<User> Users = new List<User>
        {
            new User { Id = 1, Name = "Ahmet Yılmaz", Email = "ahmet@mail.com", Role = "Admin" },
            new User { Id = 2, Name = "Ayşe Demir", Email = "ayse@mail.com", Role = "User" }
        };

        // 1. GET ALL: Tüm kullanıcıları getirir
        [HttpGet]
        public ActionResult<IEnumerable<User>> GetUsers()
        {
            return Ok(Users);
        }

        // 2. GET BY ID: ID'ye göre tek bir kullanıcı getirir
        [HttpGet("{id}")]
        public ActionResult<User> GetUser(int id)
        {
            var user = Users.FirstOrDefault(u => u.Id == id);
            if (user == null)
            {
                return NotFound(new { message = "Kullanıcı bulunamadı." });
            }
            return Ok(user);
        }

        // 3. POST: Yeni kullanıcı ekler (Validasyon içerir)
        [HttpPost]
        public ActionResult<User> CreateUser([FromBody] User newUser)
        {
            // Validasyon kontrolü
            var (isValid, errorMessage) = UserValidator.Validate(newUser);
            if (!isValid)
            {
                return BadRequest(new { message = errorMessage });
            }

            // Yeni ID atama
            newUser.Id = Users.Count > 0 ? Users.Max(u => u.Id) + 1 : 1;
            newUser.CreatedAt = DateTime.UtcNow;
            
            Users.Add(newUser);
            return CreatedAtAction(nameof(GetUser), new { id = newUser.Id }, newUser);
        }

        // 4. PUT: Kullanıcı günceller (Validasyon içerir)
        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, [FromBody] User updatedUser)
        {
            var existingUser = Users.FirstOrDefault(u => u.Id == id);
            if (existingUser == null)
            {
                return NotFound(new { message = "Güncellenecek kullanıcı bulunamadı." });
            }

            // Validasyon kontrolü
            var (isValid, errorMessage) = UserValidator.Validate(updatedUser);
            if (!isValid)
            {
                return BadRequest(new { message = errorMessage });
            }

            existingUser.Name = updatedUser.Name;
            existingUser.Email = updatedUser.Email;
            existingUser.Role = updatedUser.Role;

            return Ok(new { message = "Kullanıcı başarıyla güncellendi.", user = existingUser });
        }

        // 5. DELETE: Kullanıcı siler
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            var user = Users.FirstOrDefault(u => u.Id == id);
            if (user == null)
            {
                return NotFound(new { message = "Silinecek kullanıcı bulunamadı." });
            }

            Users.Remove(user);
            return Ok(new { message = "Kullanıcı başarıyla silindi." });
        }
    }
}