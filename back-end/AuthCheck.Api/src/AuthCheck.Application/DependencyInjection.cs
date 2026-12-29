using AuthCheck.Application.UseCases.Auth.ChangeEmail.ConfirmChange;
using AuthCheck.Application.UseCases.Auth.ChangeEmail.RequestChange;
using AuthCheck.Application.UseCases.Auth.GenerateTokens.Generic;
using AuthCheck.Application.UseCases.Auth.GenerateTokens.ValidateGeneric;
using AuthCheck.Application.UseCases.Auth.Login;
using AuthCheck.Application.UseCases.Auth.PasswordReset.ForgotPassword;
using AuthCheck.Application.UseCases.Auth.PasswordReset.Reset;
using AuthCheck.Application.UseCases.Auth.QrConsume;
using AuthCheck.Application.UseCases.Auth.QrCreate;
using AuthCheck.Application.UseCases.Auth.QrStatus;
using AuthCheck.Application.UseCases.Auth.Refresh;
using AuthCheck.Application.UseCases.Auth.Register;
using AuthCheck.Application.UseCases.Auth.UserLogin.GetAllForUser;
using AuthCheck.Application.UseCases.Auth.UserLogin.Remove;
using AuthCheck.Application.UseCases.Me.GetPermissions;
using AuthCheck.Application.UseCases.Me.GetProfile;
using AuthCheck.Application.UseCases.Me.GetRoles;
using AuthCheck.Application.UseCases.Permission.GetAll;
using AuthCheck.Application.UseCases.Permission.GetPermissionsByRol;
using AuthCheck.Application.UseCases.Permission.UpdateRolePermissions;
using AuthCheck.Application.UseCases.Role.Create;
using AuthCheck.Application.UseCases.Role.Delete;
using AuthCheck.Application.UseCases.Role.GetAll;
using AuthCheck.Application.UseCases.Role.GetById;
using AuthCheck.Application.UseCases.Role.GetByTenant;
using AuthCheck.Application.UseCases.Role.Update;
using AuthCheck.Application.UseCases.Tenant.Create;
using AuthCheck.Application.UseCases.Tenant.GetAll;
using AuthCheck.Application.UseCases.User.Create;
using AuthCheck.Application.UseCases.User.Delete;
using AuthCheck.Application.UseCases.User.GetAll;
using AuthCheck.Application.UseCases.User.GetById;
using AuthCheck.Application.UseCases.User.Update;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AuthCheck.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        // Register application services                
        services.AddScoped<RegisterUseCase>();
        services.AddScoped<LoginUseCase>();
        services.AddScoped<GetAllUsersUseCase>();
        services.AddScoped<GetUserByIdUseCase>();
        services.AddScoped<CreateUserUseCase>();
        services.AddScoped<UpdateUserUseCase>();
        services.AddScoped<DeleteUserUseCase>();
        services.AddScoped<RefreshTokenUseCase>();
        services.AddScoped<CreateQrLoginSessionUseCase>();
        services.AddScoped<ConsumeQrLoginSessionUseCase>();
        services.AddScoped<GetQrLoginStatusUseCase>();

        // Registro de los casos de uso de Me (Perfil, Roles, Permisos)
        services.AddScoped<GetProfileUseCase>();
        services.AddScoped<GetMyRolesUseCase>();
        services.AddScoped<GetMyPermissionsUseCase>();

        // Registro de los casos de uso de Roles
        services.AddScoped<CreateRoleUseCase>();
        services.AddScoped<GetAllRolesUseCase>();
        services.AddScoped<UpdateRoleUseCase>();
        services.AddScoped<DeleteRoleUseCase>();
        services.AddScoped<GetRoleByIdUseCase>();
        services.AddScoped<GetRolesByTenantIdUseCase>();

        // Registro de los casos de uso de UserLogins
        services.AddScoped<GetUserLoginsUseCase>();
        services.AddScoped<RemoveUserLoginUseCase>();
        services.AddScoped<ForgotPasswordUseCase>();
        services.AddScoped<ResetPasswordUseCase>();

        services.AddScoped<GenerateGenericTokenUseCase>();
        services.AddScoped<ValidateGenericTokenUseCase>();

        services.AddScoped<RequestChangeEmailUseCase>();
        services.AddScoped<ConfirmChangeEmailUseCase>();

        services.AddScoped<GetAllPermissionsUseCase>();
        services.AddScoped<GetPermissionsByRolUseCase>();
        services.AddScoped<UpdateRolePermissionsUseCase>();

        services.AddScoped<CreateTenantUseCase>();
        services.AddScoped<GetAllTenantsUseCase>();

        return services;
    }
}

