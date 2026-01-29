using Microsoft.EntityFrameworkCore;
using NotesApp.Data;
using NotesApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors();//CORS is needed when u want to consume this web API by another react app

builder.Services.AddScoped<NotesService>();//Creates NotesService automatically when controller asks for it.

builder.Services.AddDbContext<AppDbContext>(options =>
   options.UseSqlServer(
      builder.Configuration.GetConnectionString("DefaultConnection")
   )
);//connecting/adding the db context into the app

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors(policy =>
 policy.AllowAnyOrigin()
       .AllowAnyMethod()
       .AllowAnyHeader());
       //CORS is needed when u want to consume this web API by another react app
app.MapControllers();

app.Run();

//BOILERPLATE Program.cs CODE>>
// var builder = WebApplication.CreateBuilder(args);

// // 1️⃣ Tell ASP.NET that we are using Controllers
// builder.Services.AddControllers();

// // 2️⃣ (Optional) Swagger – only if you explicitly want it
// builder.Services.AddEndpointsApiExplorer();
// builder.Services.AddSwaggerGen();

// var app = builder.Build();

// // 3️⃣ Enable Swagger ONLY in Development
// if (app.Environment.IsDevelopment())
// {
//     app.UseSwagger();
//     app.UseSwaggerUI();
// }

// // 4️⃣ Middleware
// app.UseHttpsRedirection();

// // 5️⃣ Tell ASP.NET to use controller routes
// app.MapControllers();

// // 6️⃣ Start the app
// app.Run();
