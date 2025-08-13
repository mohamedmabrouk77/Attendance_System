using Attendance_System.AppDbContext;
using Attendance_System.Services.AttendanceRepositorys;
using Hangfire;
using Hangfire.Console;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connect = builder.Configuration.GetConnectionString("myconnection");
builder.Services.AddDbContext<dbcontext>(x => x.UseSqlServer(connect));

// Configure Hangfire
builder.Services.AddHangfire(config =>
{
    config.UseSqlServerStorage(connect);
    config.UseConsole();
});

builder.Services.AddHangfireServer();

builder.Services.AddControllers();
builder.Services.AddScoped<IAttendanceRepo, AttendanceRepo>();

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

app.UseHangfireDashboard();

RecurringJob.AddOrUpdate<IAttendanceRepo>(
    "mark-late-employees",
    repo => repo.MarkLateEmployees(null),
    "5 8 * * *"
);

RecurringJob.AddOrUpdate<IAttendanceRepo>(
    "mark-absentees",
    repo => repo.MarkAbsentees(null),
    "0 9 * * *"
);

RecurringJob.AddOrUpdate<IAttendanceRepo>(
    "auto-checkout-reminder",
    repo => repo.CheckOutAttendance(null),
    "30 16 * * *" // 4:30 PM Cairo time
);


app.Run();
