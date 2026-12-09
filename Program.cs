using Api.Endpoints;
using Microsoft.AspNetCore.Authentication;
using ApiFinal.MiddleWares;


var builder = WebApplication.CreateBuilder(args);


builder.Services.AddAuthentication("ApiKeyScheme")
    .AddScheme<AuthenticationSchemeOptions, ApiKeyAuthHandler>("ApiKeyScheme", null);
builder.Services.AddAuthorization();


var app = builder.Build();

app.UseMyExeptionHandling();


app.UseAuthentication();
app.UseAuthorization();
app.UseMyAuthorization();

app.UseMyLogger();



//All CRUD enpoints are in Endpoint.Cs file
app.MapEndPoints();
app.Run();
