using NotesApp.Data;
using NotesApp.Models;
// using System.Linq;

namespace NotesApp.Services
{
    public class NotesService
    {
        private readonly AppDbContext _context;

        public NotesService(AppDbContext context)
        {
            _context = context;//appdbcontext ka context dena zaruri he for db
        }
        public List<Notes> GetAll()
        {
            // if(note == null)
            //  return;no need to check for null conditions if u have database as it handles empty results itself 
            return _context.Notes.ToList();//for GetAll notes we have to first convert data into a list of our notes then use 'ToList()' method to return that list of notes
        }
        public Notes? Get(int id)
        {
            // if(note == null)
            //  return; no need to check for null conditions if u have database as it handles empty results itself
            return _context.Notes.FirstOrDefault(n => n.NotesId == id);//get One note by 'id', model file me 'NotesId' krky he to yahn usi ko use kia notes ki id lene k liye
        }
        public void Add( Notes note )
        {
            // note.CreatedAt = DateTime.UtcNow;
            // note.UpdatedAt = DateTime.UtcNow;
            _context.Notes.Add(note);
            _context.SaveChanges();//compulsory he add, delete, update methods me isse use krna, i.e; 'SaveChanges()' se db me changes save hongy without it methods task perform krdengy but save nhi krengy db me changes data ky
        }
        public void Delete(int id)
        {
            var note = Get(id);
            if(note == null)
              return;
            _context.Notes.Remove(note);  
            _context.SaveChanges();
        }
        public void Update(Notes note)
        {
            var oldNote = _context.Notes.FirstOrDefault(n => n.NotesId == note.NotesId);
            if(oldNote == null)
            {
                return;
            }
            oldNote.NotesTitle = note.NotesTitle;
            oldNote.NotesContent = note.NotesContent;
            // oldNote.IsArchive = note.IsArchive;
            _context.SaveChanges();
        }
    }
}
//Learnings from this service code:
// Why return types matter

// Why variables must exist before use

// Why services return data, controllers decide responses

// Why EF Core uses models, not magic

// Why SaveChanges() is mandatory

// Why naming consistency matters (NotesId vs Id)

// These are core backend fundamentals, not syntax trivia.

//BOILERPLATE SERVICES CODE>>
// namespace MyApp.Services
// {
//     public class SomeService
//     {
//         // Dependencies (database, other services)
//         private readonly ISomeDependency _dependency;

//         public SomeService(ISomeDependency dependency)
//         {
//             _dependency = dependency;
//         }

//         // Action methods
//         public ReturnType DoSomething(InputType input)
//         {
//             // 1. Validate business rules
//             // 2. Perform operations
//             // 3. Talk to database if needed
//             // 4. Return result
//         }

//         public bool CheckSomeCondition(int id)
//         {
//             // Logic only
//         }
//     }
// }
//What belongs in Services

// Services answer questions like:

// “Can this action happen?”

// “What steps are required?”

// “What rules apply here?”

// They typically:

// Talk to the database

// Validate business rules

// Combine multiple operations

// Return results (not HTTP responses)