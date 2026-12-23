using System.Text.Json;
using AuthManager.Model;

var builder=WebApplication.CreateBuilder(args);


builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app=builder.Build();
app.UseCors("FrontendPolicy");
string registerfilePath=Path.Combine(app.Environment.ContentRootPath,"Data/register.json");

var options=new JsonSerializerOptions{WriteIndented=true};

async Task Register(List<Register> user){
    string json=JsonSerializer.Serialize(user,options);
    await File.WriteAllTextAsync(registerfilePath,json);
}

async Task<List<Register>> ReadEntries(){
    if(!File.Exists(registerfilePath)){
        return new List<Register>();
    }
    string json=await File.ReadAllTextAsync(registerfilePath);
    return JsonSerializer.Deserialize<List<Register>>(json,options)?? new List<Register>();
}

app.MapGet("/api/users",async ()=>{
    var users=await ReadEntries();
    return Results.Ok(users);
});

app.MapPost("/api/users",async (Register user)=>{
    var users=await ReadEntries();
    users.Add(user);
    await Register(users);
});

app.Run();