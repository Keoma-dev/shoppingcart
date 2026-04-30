using GroceryApp.Api.Endpoints;
using GroceryApp.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

builder.AddGroceryAppDb(builder.Configuration.GetConnectionString("Sqlite"));

builder.Services
    .Configure<AhOptions>(builder.Configuration.GetSection("AhOptions"));

builder.Services
    .AddHttpClient("AhAuthService", client =>
    {
        var options = builder.Configuration.GetSection("AhOptions").Get<AhOptions>();
        client.BaseAddress = new Uri(options.BaseUrl);
    });

builder.Services
    .AddHttpClient<AhProductProvider>(client =>
    {
        var options = builder.Configuration.GetSection("AhOptions").Get<AhOptions>();
        client.BaseAddress = new Uri(options.BaseUrl);
        client.DefaultRequestHeaders.Add("X-Application", "AHWEBSHOP");
    })
    .AddHttpMessageHandler<AhAuthHandler>();

builder.Services
    .AddTransient<AhAuthHandler>()
    .AddScoped<AhAuthService>()
    .AddScoped<ProductService>();

builder.Services
    .AddValidation()
    .AddScoped<GroceryListService>()
    .AddScoped<IGroceryListRepository, GroceryListRepository>();

builder.Services.AddScoped<IProductProvider>(sp => sp.GetRequiredService<AhProductProvider>());

var connectionString = builder.Configuration.GetConnectionString("Sqlite");

var app = builder.Build();

app.MigrateDatabase();

app.MapProductsEndpoints();
app.MapGroceryListsEndpoints();

app.Run();
