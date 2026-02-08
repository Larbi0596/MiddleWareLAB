using Microsoft.AspNetCore.Components;

var builder = WebApplication.CreateBuilder(args);

//before we use middlewares we have to register their services first 
builder.Services.AddAuthentication();
builder.Services.AddAuthorization();
builder.Services.AddHttpLogging(logging =>
{
    logging.LoggingFields = Microsoft.AspNetCore.HttpLogging.HttpLoggingFields.All;
    logging.RequestBodyLogLimit = 4096;
    logging.ResponseBodyLogLimit = 4096;
});

var app = builder.Build();

//We configure the exception handeling middlware for prod and dev env

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/");
}
//after we registered the services we call the middlewares.
app.UseAuthentication();
app.UseAuthorization();
app.UseHttpLogging();

app.MapGet("/", () => "Hello World!");

//Custom middleware that logs the request path and response status and response duration.

app.Use(async (context, next) =>
{
    Console.WriteLine($"Request path is : {context.Request.Path}");
    await next();
    Console.WriteLine($" Response status Code :{context.Response.StatusCode}");
});

//middleware that tracks the request duration.

app.Use(async (context, next) =>
{
    var startTime = DateTime.UtcNow;
    await next();
    var responseTime = DateTime.UtcNow - startTime;
    Console.WriteLine($"The time duration of the response is {responseTime}");
});

app.Run();
