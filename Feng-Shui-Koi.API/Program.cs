using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Extentions;
using Feng_Shui_Koi.API.Middlewares;
using Feng_Shui_Koi.API.Validators;
using Hangfire;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: CorsConstant.PolicyName,
        policy => { policy.WithOrigins("*").AllowAnyHeader().AllowAnyMethod();});
});
builder.Services.AddControllers();
builder.Services.AddDatabase();
builder.Services.AddUnitOfWork();
builder.Services.AddServices(builder.Configuration);
builder.Services.AddJwtValidation();
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddHttpContextAccessor();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddConfigSwagger();


var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();

app.UseCors(CorsConstant.PolicyName);
if (app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = new[] { new AllowAllAuthorizationFilter() }
});

app.UseAuthentication();
app.UseAuthorization();


app.MapControllers();
app.Run();
