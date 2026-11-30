namespace FrioTrack.Api.Iam.Application.QueryServices;
public sealed record OrganizationAccount(string Id, string Name, string Email, string Role, bool Enabled);

public interface IAccountAccessQueryService {
    Task<OrganizationAccount[]> List(string authorization);
    Task<OrganizationAccount?> Find(string authorization,string id);
}
