using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cooking.Model
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public int RoleId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Patronymic { get; set; } = "";
        public DateTime DateOfBirthday { get; set; } = DateTime.Now;
        public string Phone { get; set; } = "";
        public string Address { get; set; } = "";
        public string Email {  get; set; }
        public string PassportSeries { get; set; }
        public string PassportNumber { get; set; }
        public string PassportIssuedBy { get; set; }
        public DateTime? PassportIssueDate { get; set; }
    
    public User(int userId, string userName,  string password, int roleId,
        string firstName, string lastName, string patronymic, DateTime dateOfBirthday, string phone, string address, 
        string email, string passportSeries, string passportNumber, string passportIssuedBy, DateTime? passportIssueDate)
        {
            UserId = userId;
            Username = userName;
            Password = password;
            RoleId = roleId;
            FirstName = firstName;
            LastName = lastName;
            Patronymic = patronymic;
            DateOfBirthday = dateOfBirthday;
            Phone = phone;
            Address = address;
            Email = email;
            PassportSeries = passportSeries;
            PassportNumber = passportNumber;
            PassportIssuedBy = passportIssuedBy;
            PassportIssueDate = passportIssueDate;
        }
    }
}
