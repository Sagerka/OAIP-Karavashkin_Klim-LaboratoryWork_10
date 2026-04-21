namespace laba10.Libr
{
    public class Manager
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Department { get; set; } = null!;
        public string Position { get; set; } = null!;
        public string Role { get; set; } = "User";

        
        public DateTime Birthday { get; set; }
        public decimal Salary { get; set; }
        public DateTime HireDate { get; set; }

       
        public Manager() { }

        public Manager(int id, string firstName, string lastName, DateTime birthday,
                       string email, string phoneNumber, string department, string position,
                       decimal salary, DateTime hireDate, string role = "User")
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            Birthday = birthday;
            Email = email;
            PhoneNumber = phoneNumber;
            Department = department;
            Position = position;
            Salary = salary;
            HireDate = hireDate;
            Role = role;
        }
    }
}