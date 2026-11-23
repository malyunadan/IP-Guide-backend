
using IP_Guide_backend.Services;
using IP_Guide_backend.Services.Interface;
using IP_Guide_backend.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register Services
builder.Services.AddSingleton<IIpRightsService, IpRightsService>();
builder.Services.AddSingleton<IApplicantService, ApplicantService>();
builder.Services.AddSingleton<IApplicationClassService, ApplicationClassService>();
builder.Services.AddSingleton<ITrademarkApplicationService, TrademarkApplicationService>();



// Add Swagger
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

