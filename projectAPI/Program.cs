
using Entities;
using Repositories;
using ServiceBuisnessLogic;

namespace projectAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            
            builder.Services.AddControllers();
            builder.Services.AddDbContext<DataContext>();
            builder.Services.AddScoped<ITaskRepository, TaskRepository>();
            builder.Services.AddScoped<TaskService, TaskService>();
            builder.Services.AddScoped<AssignmentService, AssignmentService>();
            builder.Services.AddScoped<ISpecRepository, SpecialityRepository>();
            builder.Services.AddScoped<VolunteerService, VolunteerService>();
            builder.Services.AddScoped<IVolunteerRepository, VolunteerRepository>();
            builder.Services.AddScoped<IAssignmentRepository, AssignmentsRepository>();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
