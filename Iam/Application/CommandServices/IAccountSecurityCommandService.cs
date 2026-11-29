namespace FrioTrack.Api.Iam.Application.CommandServices;
using FrioTrack.Api.Iam.Application.QueryServices;
public interface IAccountSecurityCommandService {
    bool RecoveryAvailable { get; }
    Task RequestReset(string email,CancellationToken cancellationToken);
    Task Reset(string token,string password,CancellationToken cancellationToken);
}
public interface IAccountAccessCommandService {
    Task<OrganizationAccount> Create(string authorization,string name,string email,string organization,string password,string role);
    Task Update(string authorization,string id,string role,bool enabled);
}
