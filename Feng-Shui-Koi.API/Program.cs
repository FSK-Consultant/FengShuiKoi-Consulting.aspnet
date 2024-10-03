using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Extentions;
using Feng_Shui_Koi.API.Middlewares;
using Feng_Shui_Koi.API.Services.Implements;
using Feng_Shui_Koi.API.Services.Interfaces;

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
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddHttpContextAccessor();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddConfigSwagger();
builder.Services.AddScoped<IPondService, PondService>();
builder.Services.AddScoped<IPaymentPlanService, PaymentPlanService>();
var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();

app.UseCors(CorsConstant.PolicyName);
if (app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();


app.MapControllers();
app.Run();
