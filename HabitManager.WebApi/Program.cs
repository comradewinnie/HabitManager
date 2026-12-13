// adaptēts pēc "UzdevumuParvaldnieks" piemēra

using Azure.Core;
using HabitManager.Data;
using HabitManager.Domain;
using HabitManager.Models;
using HabitManager.Shared.Mappings;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IHabitRepository, EfHabitRepository>();
builder.Services.AddScoped<IUserRepository, EfUserRepository>();

builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ----------- JWT pieslēgšanu saģenerēja MI -----------
var jwtSection = builder.Configuration.GetSection("Jwt");
var jwtKey = jwtSection["Key"] ?? throw new InvalidOperationException("Jwt:Key is missing.");
var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = signingKey,
            ValidateLifetime = true,
            ValidateIssuer = false,
            ValidateAudience = false
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddSwaggerGen(options =>  // lai varētu testēt ar Swagger
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter JWT token"
    });
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});
// -------------------------------------


var app = builder.Build();

using (var scope = app.Services.CreateScope())  // izveidoja MI
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();

        context.Database.Migrate();  // automātiski veic migrācijas

        DbSeeder.Seed(services);  // uzpilda datubāzi ar testa datiem, ja tā ir tukša
    }
    catch (Exception ex)
    {
        Debug.WriteLine($"An error occured while processing database: {ex.Message}");
    }
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

// ----------- Saģenerēja MI -----------
// POST credentials for registration
app.MapPost("/api/auth/register", async (RegisterDto dto, IUserRepository repository) =>
{
    var existingUser = await repository.GetUserAsync(dto.Username);
    if (existingUser is not null)
        return Results.Problem(
                detail: "This username is already taken.",
                statusCode: StatusCodes.Status409Conflict);

    User user;
    try
    {
        user = dto.ToDomain();
    }
    catch (ArgumentException ex)
    {
        return Results.Problem(
                detail: ex.Message,
                statusCode: StatusCodes.Status400BadRequest);
    }
    var hasher = new PasswordHasher<User>();
    user.PasswordHash = hasher.HashPassword(user, dto.Password);  // izveidojam paroli

    await repository.AddUserAsync(user);

    // Lai lietotājam nevajadzētu vēlreiz ielogoties:
    var claims = new[]  // ko liekam tokenā
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Name, user.Username)
    };

    var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
    var token = new JwtSecurityToken(
        claims: claims,
        expires: DateTime.UtcNow.AddHours(12),
        signingCredentials: credentials);

    var jwt = new JwtSecurityTokenHandler().WriteToken(token);  // izsniedzam tokenu
    return Results.Ok(jwt);
});

// POST credentials for login
app.MapPost("/api/auth/login", async (LoginDto dto, IUserRepository repository) =>
{
    var user = await repository.GetUserAsync(dto.Username);  // meklējam lietotāju
    if (user is null)
        return Results.Problem(
                detail: "This username does not exist.",
                statusCode: StatusCodes.Status401Unauthorized);

    var hasher = new PasswordHasher<User>();
    var result = hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);  // pārbaudam paroli
    if (result == PasswordVerificationResult.Failed)
        return Results.Problem(
                detail: "Incorrect password.",
                statusCode: StatusCodes.Status401Unauthorized);

    var claims = new[]
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Name, user.Username)
    };

    var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
    var token = new JwtSecurityToken(
        claims: claims,
        expires: DateTime.UtcNow.AddHours(12),
        signingCredentials: credentials);

    var jwt = new JwtSecurityTokenHandler().WriteToken(token);
    return Results.Ok(jwt);
});

static string? GetCurrentUserId(ClaimsPrincipal user) => user.FindFirstValue(ClaimTypes.NameIdentifier);
// -------------------------------------

// GET all habits by user
app.MapGet("/api/habits", async (ClaimsPrincipal user, IHabitRepository repository) =>
{
    try
    {
        var userId = GetCurrentUserId(user);
        if (string.IsNullOrEmpty(userId))
            return Results.Problem(
                detail: "User ID is missing in token.",
                statusCode: StatusCodes.Status401Unauthorized);

        var domainHabits = await repository.GetUserHabitsAsync(userId);
        var dtoHabits = domainHabits.Select(hb => hb.ToDto()).ToList();  // MI saīsināja manu garu pierakstu ar foreach

        return Results.Ok(dtoHabits);
    }
    catch (Exception ex)
    {
        Debug.WriteLine($"GetUserHabitsAsync error: {ex.Message}");
        return Results.Problem(
            detail: "Failed to load habits on server. Try later.",
            statusCode: StatusCodes.Status500InternalServerError);    // MI piedāvāja atgriezt kļūdas kā JSON objektus
    }
}).RequireAuthorization();

// GET habit by id
app.MapGet("/api/habits/{id}", async (ClaimsPrincipal user, Guid id, IHabitRepository repository) =>
{
    try
    {
        var userId = GetCurrentUserId(user);
        if (string.IsNullOrEmpty(userId))
            return Results.Problem(
                detail: "User ID is missing in token.",
                statusCode: StatusCodes.Status401Unauthorized);

        var hb = await repository.GetHabitAsync(id);
        if (hb == null)
            return Results.Problem(
                detail: "This habit does not exist.",
                statusCode: StatusCodes.Status404NotFound);

        if (hb.UserId != userId)
            return Results.Problem(
                detail: "This habit is owned by another user.",
                statusCode: StatusCodes.Status403Forbidden);

        return Results.Ok(hb.ToDto());
    }
    catch (Exception ex)
    {
        Debug.WriteLine($"GetHabitAsync error: {ex.Message}");
        return Results.Problem(
            detail: "Failed to load habit on server. Try later.",
            statusCode: StatusCodes.Status500InternalServerError);
    }
}).RequireAuthorization();

// GET habit completion history
app.MapGet("/api/habits/{id}/completion-history", async (ClaimsPrincipal user, Guid id, IHabitRepository repository) =>
{
    try
    {
        var userId = GetCurrentUserId(user);
        if (string.IsNullOrEmpty(userId))
            return Results.Problem(
                detail: "User ID is missing in token.",
                statusCode: StatusCodes.Status401Unauthorized);

        var hb = await repository.GetHabitAsync(id);
        if (hb == null)
            return Results.Problem(
                detail: "This habit does not exist.",
                statusCode: StatusCodes.Status404NotFound);

        if (hb.UserId != userId)
            return Results.Problem(
                detail: "This habit is owned by another user.",
                statusCode: StatusCodes.Status403Forbidden);

        var domainHistory = await repository.GetHabitCompletionHistoryAsync(id);
        var dtoHistory = domainHistory.Select(record => record.ToDto()).ToList();

        return Results.Ok(dtoHistory);
    }
    catch (Exception ex)
    {
        Debug.WriteLine($"GetHabitCompletionHistoryAsync error: {ex.Message}");
        return Results.Problem(
            detail: "Failed to load completion history on server. Try later.",
            statusCode: StatusCodes.Status500InternalServerError);
    }
}).RequireAuthorization();

// POST new habit
app.MapPost("/api/habits", async (ClaimsPrincipal user, CreateHabitDto dto, IHabitRepository repository) =>
{
    try
    {
        var userId = GetCurrentUserId(user);
        if (string.IsNullOrEmpty(userId))
            return Results.Problem(
                detail: "User ID is missing in token.",
                statusCode: StatusCodes.Status401Unauthorized);

        var hb = dto.ToDomain(userId);
        await repository.AddHabitAsync(hb);

        return Results.Created($"/api/habits/{hb.Id}", hb.ToDto());
    }
    catch (ArgumentException ex)
    {
        return Results.Problem(
            detail: ex.Message,
            statusCode: StatusCodes.Status400BadRequest);
    }
    catch (Exception ex)
    {
        Debug.WriteLine($"AddHabitAsync error: {ex.Message}");
        return Results.Problem(
            detail: "Failed to create habit on server. Try later.",
            statusCode: StatusCodes.Status500InternalServerError);
    }
}).RequireAuthorization();

// POST new completion record to the habit
app.MapPost("/api/habits/{id}/complete", async (ClaimsPrincipal user, MarkHabitAsCompleteDto dto, IHabitRepository repository) =>
{
    try
    {
        var userId = GetCurrentUserId(user);
        if (string.IsNullOrEmpty(userId))
            return Results.Problem(
                detail: "User ID is missing in token.",
                statusCode: StatusCodes.Status401Unauthorized);

        var hb = await repository.GetHabitAsync(dto.HabitId);
        if (hb == null)
            return Results.Problem(
                detail: "This habit does not exist.",
                statusCode: StatusCodes.Status404NotFound);

        if (hb.UserId != userId)
            return Results.Problem(
                detail: "This habit is owned by another user.",
                statusCode: StatusCodes.Status403Forbidden);

        await repository.AddCompletionRecordAsync(dto.HabitId, dto.CompletedAt);
        return Results.Ok();
    }
    catch (InvalidOperationException ex)
    {
        return Results.Problem(
            detail: ex.Message,
            statusCode: StatusCodes.Status400BadRequest);
    }
    catch (Exception ex)
    {
        Debug.WriteLine($"AddCompletionRecordAsync error: {ex.Message}");
        return Results.Problem(
            detail: "Failed to update habit on server. Try later.",
            statusCode: StatusCodes.Status500InternalServerError);
    }
}).RequireAuthorization();

// PUT existing habit
app.MapPut("/api/habits/{id}", async (ClaimsPrincipal user, Guid id, UpdateHabitDto dto, IHabitRepository repository) =>
{
    if (id != dto.HabitId)  // MI pievienoja šo
        return Results.Problem(
            detail: "ID mismatch in the request.",
            statusCode: StatusCodes.Status400BadRequest);

    try
    {
        var userId = GetCurrentUserId(user);
        if (string.IsNullOrEmpty(userId))
            return Results.Problem(
                detail: "User ID is missing in token.",
                statusCode: StatusCodes.Status401Unauthorized);

        var hb = await repository.GetHabitAsync(id);
        if (hb == null)
            return Results.Problem(
                detail: "This habit does not exist.",
                statusCode: StatusCodes.Status404NotFound);

        if (hb.UserId != userId)
            return Results.Problem(
                detail: "This habit is owned by another user.",
                statusCode: StatusCodes.Status403Forbidden);

        await repository.UpdateHabitDetailsAsync(dto.HabitId, dto.Title, dto.Description, dto.Periodicity);
        return Results.Ok();
    }
    catch (ArgumentException ex)
    {
        return Results.Problem(
            detail: ex.Message,
            statusCode: StatusCodes.Status400BadRequest);
    }
    catch (Exception ex)
    {
        Debug.WriteLine($"UpdateHabitDetailsAsync error: {ex.Message}");
        return Results.Problem(
            detail: "Failed to update habit on server. Try later.",
            statusCode: StatusCodes.Status500InternalServerError);
    }
}).RequireAuthorization();

// PUT existing habit (toggle status)
app.MapPut("/api/habits/{id}/toggle-status", async (ClaimsPrincipal user, Guid id, IHabitRepository repository) =>
{
    try
    {
        var userId = GetCurrentUserId(user);
        if (string.IsNullOrEmpty(userId))
            return Results.Problem(
                detail: "User ID is missing in token.",
                statusCode: StatusCodes.Status401Unauthorized);

        var hb = await repository.GetHabitAsync(id);
        if (hb == null)
            return Results.Problem(
                detail: "This habit does not exist.",
                statusCode: StatusCodes.Status404NotFound);

        if (hb.UserId != userId)
            return Results.Problem(
                detail: "This habit is owned by another user.",
                statusCode: StatusCodes.Status403Forbidden);

        await repository.UpdateHabitStatusAsync(id);
        return Results.Ok();
    }
    catch (Exception ex)
    {
        Debug.WriteLine($"UpdateHabitStatusAsync error: {ex.Message}");
        return Results.Problem(
            detail: "Failed to update habit on server. Try later.",
            statusCode: StatusCodes.Status500InternalServerError);
    }
}).RequireAuthorization();

// DELETE habit
app.MapDelete("/api/habits/{id}", async (ClaimsPrincipal user, Guid id, IHabitRepository repository) =>
{
    try
    {
        var userId = GetCurrentUserId(user);
        if (string.IsNullOrEmpty(userId))
            return Results.Problem(
                detail: "User ID is missing in token.",
                statusCode: StatusCodes.Status401Unauthorized);

        var hb = await repository.GetHabitAsync(id);
        if (hb == null)
            return Results.Problem(
                detail: "This habit does not exist.",
                statusCode: StatusCodes.Status404NotFound);

        if (hb.UserId != userId)
            return Results.Problem(
                detail: "This habit is owned by another user.",
                statusCode: StatusCodes.Status403Forbidden);

        await repository.DeleteHabitAsync(id);
        return Results.Ok();
    }
    catch (Exception ex)
    {
        Debug.WriteLine($"DeleteHabitAsync error: {ex.Message}");
        return Results.Problem(
            detail: "Failed to delete habit on server. Try later.",
            statusCode: StatusCodes.Status500InternalServerError);
    }
}).RequireAuthorization();

app.Run();