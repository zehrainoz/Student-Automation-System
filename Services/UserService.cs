using Microsoft.EntityFrameworkCore;
using StudentAutomationSystem.Api.Data;
using StudentAutomationSystem.Api.Entities;
using System.Security.Cryptography;
using System.Text;

namespace StudentAutomationSystem.Api.Services
{
    //Service class that handles user registration and login operations
    public class UserService
    {
        private readonly AppDbContext _context;

        //Constructor that receives the application's DbContext via dependency injection
        public UserService(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }

        //Registers a new Admin with hashed password
        public async Task RegisterAdminAsync(string userName, string password, string fullName, string email)
        {
            var adminUser = new Admin
            {
                UserName = userName,
                PasswordHash = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(password))),
                FullName = fullName,
                Email = email,
                Role = "Admin"
            };

            _context.Users.Add(adminUser);
            await _context.SaveChangesAsync();
        }

        //Registers a new Teacher with hashed password and a specific branch
        public async Task RegisterTeacherAsync(string userName, string password, string fullName, string email, string branch)
        {
            var teacherUser = new Teacher
            {
                UserName = userName,
                PasswordHash = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(password))),
                FullName = fullName,
                Email = email,
                Role = "Teacher",
                Branch = branch
            };

            _context.Users.Add(teacherUser);
            await _context.SaveChangesAsync();
        }

        //Registers a new Student with hashed password and a student number
        public async Task RegisterStudentAsync(string userName, string password, string fullName, string email, string studentNumber)
        {
            var studentUser = new Student
            {
                UserName = userName,
                PasswordHash = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(password))),
                FullName = fullName,
                Email = email,
                Role = "Student",
                StudentNumber = studentNumber
            };

            _context.Users.Add(studentUser);
            await _context.SaveChangesAsync();
        }

        //Authenticates a user by verifying username and password hash
        public async Task<string> LoginAsync(string userName, string password)
        {   
            //Searches the user by userName
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == userName);

            if (user == null)
            {
                return "User not found.";
            }

            //Computes hash of the provided password
            var passwordHash = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(password)));

            //Compares stored hash with computed hash
            if (user.PasswordHash != passwordHash)
            {
                return "Login failed: incorrect password.";
            }

            return $"Login successful! Welcome, {user.FullName}.";
        }

    }
}