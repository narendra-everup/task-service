using TaskService.Data;

var Builder = WebApplication.CreateBuilder(args);

Builder.Services.AddControllers();
Builder.Services.AddEndpointsApiExplorer();
Builder.Services.AddSwaggerGen();
Builder.Services.AddSingleton<DapperContext>();

var App = Builder.Build();

if (App.Environment.IsDevelopment())
{
    App.UseSwagger();
    App.UseSwaggerUI();
}

App.MapControllers();
App.Run();
