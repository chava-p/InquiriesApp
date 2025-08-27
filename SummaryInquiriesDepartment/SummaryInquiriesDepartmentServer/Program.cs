using Microsoft.EntityFrameworkCore;
using SummaryInquiriesDepartmentData;
using SummaryInquiriesDepartmentService;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy => policy
            .AllowAnyOrigin()   
            .AllowAnyHeader()
            .AllowAnyMethod());
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

    builder.Services.AddScoped<InquiryService>();
builder.Services.AddScoped<DepartmentService>();
builder.Services.AddScoped<ReportService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// *** ��� ������ �� ��CORS ���� Authorization ***
app.UseCors("AllowAngular");

app.UseAuthorization();

app.MapControllers();

app.Run();
