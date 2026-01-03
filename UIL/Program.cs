using BLL;
using Core;
using Dao.Entities;
using Mapper;
using Microsoft.OpenApi;
using Repository;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<AbstractContext<tgroup>>(_ =>
    new AbstractContext<tgroup>("Host=localhost;Port=5432;Database=Core_Entity;Username=postgres;Password=12345;"));

builder.Services.AddScoped<AbstractContext<tproperty>>(_ =>
    new AbstractContext<tproperty>("Host=localhost;Port=5432;Database=Core_Entity;Username=postgres;Password=12345;"));

builder.Services.AddScoped<AbstractContext<trelation>>(_ =>
    new AbstractContext<trelation>("Host=localhost;Port=5432;Database=Core_Entity;Username=postgres;Password=12345;"));

builder.Services.AddScoped<IRepository<tgroup>, TGROUPRepository>();
builder.Services.AddScoped<IRepository<tproperty>, TPROPERTYRepository>();
builder.Services.AddScoped<IRelation<trelation>, TRELATIONRepository>();

builder.Services.AddScoped<TgroupMapper>();
builder.Services.AddScoped<TpropertyMapper>();
builder.Services.AddScoped<TrelationMapper>();

builder.Services.AddScoped<TgroupBll>();
builder.Services.AddScoped<TpropertyBll>();
builder.Services.AddScoped<TrelationBll>();

builder.Services.AddControllers();
builder.Services.AddControllersWithViews();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Shop BLL API",
        Version = "v1",
        Description = "API"
    });
});

builder.Services.AddLogging(logging =>
{
    logging.AddConsole();
    logging.AddDebug();
    logging.AddConfiguration(builder.Configuration.GetSection("Logging"));
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
