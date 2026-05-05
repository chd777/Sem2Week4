namespace Sem2Week4.Data.Entities
{
    public class Student
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;

        public DateTime DateOfBirth { get; set; }

        public int Phone { get; set; }

        public string Email { get; set; } = null!;
        
    }
}
