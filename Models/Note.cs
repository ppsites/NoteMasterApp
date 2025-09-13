using System.ComponentModel.DataAnnotations;

namespace NotesApp.Models
{
    public class Note
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="Please Enter Title")]
        public string Title { get; set; } = string.Empty;
        [Required(ErrorMessage = "Please Enter Content")]
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string Priority { get; set; } = "Low"; 
    }
}
