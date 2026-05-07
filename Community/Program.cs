using Community.Repository;
using Community.Repository.Interfaces;
using Community.Repository.Repos;
using Microsoft.AspNetCore.Builder;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<CommunityContext>();
builder.Services.AddScoped<IUser, UserRepo>();
builder.Services.AddScoped<IBlogPost, BlogpostRepo>();
builder.Services.AddScoped<IComment, CommentRepo>();
builder.Services.AddScoped<ICategory, CategoryRepo>();
builder.Services.AddScoped<ICommunityContext, CommunityContext>();


var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();



app.UseRouting();
app.UseEndpoints(endpoints => { endpoints.MapControllers(); });



app.Run();


