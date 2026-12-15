namespace OtoGPT.Application;

/// <summary>Port for the current authenticated user, resolved from the Supabase JWT by the API.</summary>
public interface ICurrentUser
{
    Guid UserId { get; }
    Guid? CompanyId { get; }
}
