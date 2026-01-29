namespace NotesApp.Models
{
    public class Notes
    {
        public int NotesId { get; set; }
        public string? NotesTitle { get; set; }
        public string? NotesContent { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        // public bool IsArchive { get; set; }

    }
}

//BOILERPLATE MODELS CODE>>

// namespace MyApp.Models
// {
//     public class SomeEntity
//     {
//         // Identity
//         public int Id { get; set; }

//         // Core data
//         public string SomeText { get; set; }
//         public int SomeNumber { get; set; }
//         public DateTime CreatedAt { get; set; }

//         // Optional state
//         public bool IsActive { get; set; }

//         // Relationships (if needed)
//         // public ICollection<OtherEntity> Others { get; set; }
//     }
// }