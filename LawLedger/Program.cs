using Domain.Contracts;
using FluentValidation;
using FluentValidation.AspNetCore;
using Hangfire;
using Hangfire;
using Hangfire.SqlServer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Persistence;
using Persistence.Repositories;
using Persistence.Validation;
using Services;
using Services.Abstractions;
using Services.Jobs;
using Services.MappingProfiles;
using System.Reflection.Metadata;
using System.Threading.RateLimiting;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


builder.Services.AddControllers();
   

var connString = builder.Configuration.GetConnectionString("DefultSqlConnection");
builder.Services.AddDbContext<LowDbContext>(options => options.UseSqlServer(connString));

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IMessageService, MessageService>();
builder.Services.AddScoped<IServiceManager, ServiceManager>();
builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<ICaseRepository, CaseRepository>();
builder.Services.AddScoped<ILawyerRepository, LawyerRepository>();
builder.Services.AddScoped<ILawyerRatingRepository, LawyerRatingRepository>();
builder.Services.AddScoped<IDocumentRepository, DocumentRepository>();
builder.Services.AddScoped<ICourtRepository, CourtRepository>();
builder.Services.AddScoped<IHearingRepository, HearingRepository>();
builder.Services.AddScoped<IConsultationBookingRepository, ConsultationBookingRepository>();
builder.Services.AddScoped<ILawyerAvailabilityRepository, LawyerAvailabilityRepository>();



builder.Services.AddScoped<CaseDeadlineReminderJob>();
builder.Services.AddScoped<HearingReminderJob>();



builder.Services.AddAutoMapper(cfg =>
{}, AppDomain.CurrentDomain.GetAssemblies());


builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();
builder.Services.AddValidatorsFromAssemblyContaining<ClientValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<CaseValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<LawyerValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<LawyerRatingValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<CourtValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<HearingValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<ConsultationBookingValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<LawyerAvailabilityValidator>();




// Hangfire
builder.Services.AddHangfire(config =>
    config.UseSqlServerStorage(connString, new SqlServerStorageOptions
    {
        CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
        SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
        QueuePollInterval = TimeSpan.Zero,
        UseRecommendedIsolationLevel = true,
        DisableGlobalLocks = true
    }));

// Rate Limiter
builder.Services.AddRateLimiter(options => options.AddFixedWindowLimiter("FixedPolicy" ,opt =>
{
    opt.Window = TimeSpan.FromMinutes(1);    
    opt.PermitLimit = 5;                   
    opt.QueueLimit = 2;                      
    opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
}
));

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
app.UseRateLimiter();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.UseHangfireDashboard();
app.UseHangfireServer();

BackgroundJob.Enqueue<CaseDeadlineReminderJob>(job => job.ExecuteAsync());
BackgroundJob.Enqueue<HearingReminderJob>(job => job.ExecuteAsync());


RecurringJob.AddOrUpdate<CaseDeadlineReminderJob>(
    job => job.ExecuteAsync(),
    "0 8 * * *"
);

RecurringJob.AddOrUpdate<HearingReminderJob>(
    job => job.ExecuteAsync(),
    "0 8 * * *");


app.Run();
