using BhnBusinessLogic.IServices;
using BhnBusinessLogic.Services;
using BhnDataAccess.IRepository;
using BhnDataAccess.Models;
using BhnDataAccess.Repository;
using Microsoft.AspNetCore.OData;
using Microsoft.EntityFrameworkCore;
using Microsoft.OData.Edm;
using Microsoft.OData.ModelBuilder;
using System;

static IEdmModel GetEdmModel()
{

    ODataConventionModelBuilder builder = new ODataConventionModelBuilder();
    
    return builder.GetEdmModel();
}

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddOData(options =>
{
    options.Select().Filter().Count().OrderBy().Expand().SetMaxTop(100);

    options.EnableQueryFeatures();
    var routeOptions = options.AddRouteComponents("odata", GetEdmModel()).RouteOptions;

    routeOptions.EnableQualifiedOperationCall = true;
    routeOptions.EnableKeyInParenthesis = false;
});

builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbBhnContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Db")));

builder.Services.AddScoped<IProductServices, ProductServices>();
builder.Services.AddScoped<IProductRepos, ProductRepos>();

builder.Services.AddScoped<ICategoryRepos, CategoryRepos>();
builder.Services.AddScoped<ICategoryServices, CategoryServices>();

builder.Services.AddScoped<IStatisticRepos, StatisticRepos>();
builder.Services.AddScoped<IStatisticServices, StatisticServices>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseODataBatching();
app.UseRouting();
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
