namespace Sem2Week4.Data.Entities
{
    public class ModeuleInstructor
    {
        public int ModuleId { get; set; }
        public Module Module { get; set; }
        
        public int InstructorId { get; set; }
        public Instructor Instructor { get; set; }
    }
}
