using DentalRes.Model.Exceptions;
using DentalRes.Model.Requests;
using DentalRes.Model.Responses;
using DentalRes.Services.Database;
using DentalRes.Services.Database.Configurations;
using DentalRes.Services.Interfaces;
using DentalRes.Services.Security;
using MapsterMapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DentalRes.Services.Auth;

public class AuthService(DentalResDbContext context, ITokenService tokenService, IMapper mapper) : IAuthService
{
    private const string InvalidCredentialsMessage = "Pogrešno korisničko ime ili lozinka.";
    private const string BlockedMessage = "Vaš račun je blokiran. Za više informacija obratite se administratoru.";

    // SQL Server error numbers for a violated unique index / unique constraint.
    private static readonly int[] UniqueViolationErrorNumbers = [2601, 2627];

    // Verified when the username does not exist, so a failed login takes the same time either way
    // and the response time does not reveal which usernames exist.
    private static readonly string DummyPasswordHash = PasswordHasher.Hash(Guid.NewGuid().ToString());

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var username = request.Username.Trim();
        var user = await UsersWithRoles().FirstOrDefaultAsync(u => u.Username == username, cancellationToken);

        var passwordValid = PasswordHasher.Verify(request.Password, user?.PasswordHash ?? DummyPasswordHash);
        if (user is null || !passwordValid)
        {
            throw new BusinessException(InvalidCredentialsMessage);
        }

        // Checked only after the password, so the message cannot be used to find out which accounts exist.
        if (user.IsBlocked)
        {
            throw new BusinessException(BlockedMessage);
        }

        return CreateResponse(user);
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        var username = request.Username.Trim();
        var email = request.Email.Trim();

        if (await context.Users.AnyAsync(u => u.Username == username, cancellationToken))
        {
            throw new BusinessException($"Korisničko ime „{username}“ je već zauzeto. Odaberite drugo.");
        }

        if (await context.Users.AnyAsync(u => u.Email == email, cancellationToken))
        {
            throw new BusinessException($"Račun s e-mail adresom „{email}“ već postoji.");
        }

        var user = new User
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Username = username,
            Email = email,
            PhoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber) ? null : request.PhoneNumber.Trim(),
            PasswordHash = PasswordHasher.Hash(request.Password),
            RegisteredAt = DateTime.UtcNow,
            // Self-registration always creates a patient; roles are never taken from the client.
            UserRoles = [new UserRole { RoleId = RoleConfiguration.PatientId }]
        };

        context.Users.Add(user);
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is SqlException sqlException &&
                  UniqueViolationErrorNumbers.Contains(sqlException.Number))
        {
            // Another registration with the same username or e-mail finished in the meantime.
            throw new BusinessException("Korisničko ime ili e-mail adresa su već zauzeti. Pokušajte ponovo.");
        }

        var registered = await UsersWithRoles().FirstAsync(u => u.Id == user.Id, cancellationToken);
        return CreateResponse(registered);
    }

    private IQueryable<User> UsersWithRoles() =>
        context.Users.AsNoTracking().Include(u => u.UserRoles).ThenInclude(ur => ur.Role);

    private AuthResponse CreateResponse(User user)
    {
        var (token, expiresAt) = tokenService.CreateToken(user);
        return new AuthResponse(token, expiresAt, mapper.Map<UserResponse>(user));
    }
}
