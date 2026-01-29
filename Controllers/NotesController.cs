using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using NotesApp.Models;
using NotesApp.Services;
namespace NotesApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotesController : ControllerBase
    {
        private readonly NotesService _service;
        public NotesController(NotesService service)
        {
            _service = service;
        }
        [HttpGet]//For All Notes
        public IActionResult GetAllNotes()
        {
            var AllNotes = _service.GetAll();
            if(AllNotes == null)
              return NotFound();
            return Ok(AllNotes);
        }
        [HttpGet("{id}")]//For Single Note
        public IActionResult GetNote(int id)
        {
            var SingleNote = _service.Get(id);
            if(SingleNote == null)
              return NotFound();
            return Ok(SingleNote);
        }
        [HttpPost]
        public IActionResult CreateNotes(Notes note)
        {
            _service.Add(note);
            return Created("", note);
        }
        [HttpPut("{id}")]
        public IActionResult UpdateNotes(int id, Notes note)
        {
            note.NotesId = id;//separately using and assigning 'id' here and joining that with 'note' so in next line update method only note with that id will be updated and 'NotesId' is the same from db which is already defined in our db and is primary key of our notes table in our db
            _service.Update(note);
            return Ok(note);
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteNote(int id)
        {
            _service.Delete(id);
            return NoContent();  
        }

    }
}
//BOILERPLATE CONTROLLER CODE>>

//using Microsoft.AspNetCore.Mvc;
// namespace MyApp.Controllers
// {
//     [ApiController]
//     [Route("api/[controller]")]
//     public class SomeController : ControllerBase
//     {
//         private readonly SomeService _service;

//         public SomeController(SomeService service)
//         {
//             _service = service;
//         }

//         [HttpGet]
//         public IActionResult GetSomething()
//         {
//             var result = _service.DoSomething/GetAll/Get();
//             return Ok(result);
//         }

//         [HttpPost]
//         public IActionResult CreateSomething(InputModel input)
//         {
//             var result = _service.DoSomething/Add(input);
//             return Created("", result);
//         }
//         [HttpPut("{id}")]
//                 public IActionResult UpdateSomething(int id, InputModel input)
//                 {
//                    _service.Update(input);
//                     return Ok(input);
//                 }

//         [HttpDelete("{id}")]
//         public IActionResult DeleteSomething(int id)
//         {
//             _service.DoSomething/Delete(id);
//             return NoContent();
//         }
//     }
// }

//Controller file Ask: “What URL triggers which action?”Konse URL sey konsa kam hoga.. Controllers map URLs → logic → responses. is direction me Controller code likho/socho

// Controllers translate HTTP requests into service calls and translate results back into HTTP responses.

// That’s it. Nothing more.

// They should feel boring.

// Real-life analogy

// A customer support agent:

// Listens to the request

// Passes it to the right department

// Sends back the response

// They don’t make company policy.

// What belongs in Controllers

// Controllers handle:

// Routing

// HTTP verbs (GET, POST, PUT, DELETE)

// Input validation (basic)

// Calling services

// Returning status codes

// They answer:

// “What happens when someone hits this URL?”

// What does NOT belong in Controllers

// ❌ Database logic
// ❌ Complex rules
// ❌ Business decisions
// ❌ Repeated logic

// If a controller grows too big → logic leaked from services.

// Mental template

// When writing a controller method, ask:

// What request came in?

// What data does it need?

// Which service should handle this?

// What response should I return?

// If you see loops, calculations, or conditions multiplying → wrong layer.