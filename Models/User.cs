namespace EfDemo.Models
{
    public class User
    {
        public int Id { get; set; }          // Primary Key
        public string Name { get; set; }     // Required
        public string Email { get; set; }    // Optional
        public string Mobile { get; set; }   // Required
    }
}