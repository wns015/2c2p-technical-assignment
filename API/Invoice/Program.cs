using Invoice.Services;
using Invoice.Services.Interfaces;
using Library.Contexts;
using Library.Contexts.Models;
using Library.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<TCTPContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("TCTPDataBase")), ServiceLifetime.Transient);
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddMvc();
builder.Services.AddScoped<IUploadFileService, UploadFileService>();
builder.Services.AddScoped<IRepository<TransactionsTableModel>, Repository<TransactionsTableModel>>();
builder.Services.AddScoped<IRepository<FileUploadHistoryTableModel>, Repository<FileUploadHistoryTableModel>>();
builder.Services.AddScoped<IRepository<CurrenciesTableModel>, Repository<CurrenciesTableModel>>();
builder.Services.AddScoped<IRepository<StatusCodesTableModel>, Repository<StatusCodesTableModel>>();
builder.Services.AddScoped<ITransactionQueryService, TransactionQueryService>();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
