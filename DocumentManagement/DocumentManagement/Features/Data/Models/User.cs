using DocumentManagement.Features.Data.Enums;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using System.ComponentModel.DataAnnotations;

namespace DocumentManagement.Features.Data.Models
{
    public class User
    {
        [Key]
       
        public int Id { get; set; }
        [Required ,MaxLength(100)]
        public string Name { get; set; }
        [Required ,MaxLength(100),EmailAddress]
        public string Email { get; set; }
        [Required,MaxLength(20)]
        public string Username { get; set; }
        [Required, MaxLength(100)]
        public string Password { get; set; }    

        public Roles Role { get; set; }= Roles.User;
    }
}
