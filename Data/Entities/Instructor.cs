namespace Sem2Week4.Data.Entities
{
    public class Instructor
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;  
        public DateTime HireDate { get; set; }

    }
}
