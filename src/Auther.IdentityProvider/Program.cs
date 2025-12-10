using Auther.IdentityProvider;
using Auther.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services
    .AddPersistenceServices(builder.Configuration)
    .AddIdentityProviderServices(builder.Configuration);

// Configure the HTTP request pipeline.
var app = builder.Build();

app.UseDeveloperExceptionPage();

app.UseForwardedHeaders();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.UseHttpsRedirection();

app.UseEndpoints(options =>
{
    options.MapControllers();
    options.MapDefaultControllerRoute();
});

app.Run();
