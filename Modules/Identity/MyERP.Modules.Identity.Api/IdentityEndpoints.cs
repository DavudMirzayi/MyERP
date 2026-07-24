using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using MyERP.BuildingBlocks.Application.Errors;
using MyERP.Modules.Identity.Api.Extensions;
using MyERP.Modules.Identity.Api.Features.Authentication.Login;
using MyERP.Modules.Identity.Api.Features.Authentication.Logout;
using MyERP.Modules.Identity.Api.Features.Authentication.RefreshToken;
using MyERP.Modules.Identity.Api.Features.Authentication.RevokeToken;
using MyERP.Modules.Identity.Api.Features.Users.ChangePassword;
using MyERP.Modules.Identity.Application.Features.Authentication.Logout;
using MyERP.Modules.Identity.Application.Features.Authentication.RefreshToken;
using MyERP.Modules.Identity.Application.Features.Authentication.RegisterUser;
using MyERP.Modules.Identity.Application.Features.Authentication.RevokeToken;
using MyERP.Modules.Identity.Application.Features.Users.ActivateUser;
using MyERP.Modules.Identity.Application.Features.Users.AssignRole;
using MyERP.Modules.Identity.Application.Features.Users.ChangePassword;
using MyERP.Modules.Identity.Application.Features.Users.CreateUserByAdmin;
using MyERP.Modules.Identity.Application.Features.Users.DeleteUser;
using MyERP.Modules.Identity.Application.Features.Users.GetCurrentUser;
using MyERP.Modules.Identity.Application.Features.Users.GetMySessions;
using MyERP.Modules.Identity.Application.Features.Users.GetUsers;
using MyERP.Modules.Identity.Application.Features.Users.RemoveRole;
using MyERP.Modules.Identity.Application.Features.Users.SuspendUser;
using MyERP.Modules.Identity.Application.Features.Users.UpdateUser;
using MyERP.Modules.Identity.Contracts.Features.Users.CreateUser;

namespace MyERP.Modules.Identity.Api
{
    public static class IdentityEndpoints
    {
        public static IEndpointRouteBuilder MapIdentityEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/identity").WithTags("Identity");

            group.MapPost("/login", LoginEndpoint.HandleAsync);

            group.MapPost("/refresh-token", async (RefreshTokenRequest req, ISender sender, HttpContext ctx) =>
            {
                var command = new RefreshTokenCommand(req.RefreshToken, req.DeviceId, ctx.Connection.RemoteIpAddress?.ToString(), ctx.Request.Headers.UserAgent);

                var result = await sender.Send(command);

                return result.Match(Results.Ok, error => error.ToHttpResult());
            });

            group.MapPost("/logout", async (LogoutRequest req, ISender sender, HttpContext ctx) =>
            {
                var command = new LogoutCommand(req.RefreshToken, req.SessionId, req.DeviceId, ctx.Connection.RemoteIpAddress?.ToString(), ctx.Request.Headers.UserAgent);

                var result = await sender.Send(command);

                return result.Match(() => Results.NoContent(), error => error.ToHttpResult());
            });

            group.MapPost("/change-password", async (ChangePasswordRequest req, ISender sender) =>
            {
                var command = new ChangePasswordCommand(req.CurrentPassword, req.NewPassword, req.ConfirmPassword);

                var result = await sender.Send(command);

                return result.Match(() => Results.NoContent(), error => error.ToHttpResult());
            }).RequireAuthorization();

            //
            group.MapPost("/revoke-token", async (RevokeTokenRequest req, ISender sender) =>
            {
                var result = await sender.Send(new RevokeTokenCommand(req.RefreshToken));
                return result.Match(() => Results.NoContent(), error => error.ToHttpResult());
            }).RequireAuthorization();

            group.MapGet("/me", async (ISender sender) =>
            {
                var result = await sender.Send(new GetCurrentUserQuery());
                return result.Match(Results.Ok, error => error.ToHttpResult());
            }).RequireAuthorization();

            group.MapGet("/my-sessions", async (ISender sender) =>
            {
                var result = await sender.Send(new GetMySessionsQuery());
                return result.Match(Results.Ok, error => error.ToHttpResult());
            }).RequireAuthorization();

            //group.MapPost("/validate-token", async (ValidateTokenRequest req, ISender sender) =>
            //{
            //    // منطق ولیدیشن توکن
            //    // ...
            //});

            //
            // IdentityEndpoints.cs (به‌روزرسانی‌شده)

            group.MapPost("/users/suspend", async (SuspendUserCommand req, ISender sender) =>
            {
                var result = await sender.Send(req);
                return result.Match(Results.NoContent, error => error.ToHttpResult());
            }).RequireAuthorization();

            group.MapPost("/users/assign-role", async (AssignRoleCommand req, ISender sender) =>
            {
                var result = await sender.Send(req);
                return result.Match(Results.NoContent, error => error.ToHttpResult());
            }).RequireAuthorization();

            group.MapGet("/users", async (ISender sender) =>
            {
                var result = await sender.Send(new GetUsersQuery());
                return result.Match(Results.Ok, error => error.ToHttpResult());
            }).RequireAuthorization();

            group.MapPost("/users/delete", async (DeleteUserCommand req, ISender sender) =>
            {
                var result = await sender.Send(req);
                return result.Match(Results.NoContent, error => error.ToHttpResult());
            }).RequireAuthorization();

            group.MapPost("/users/remove-role", async (RemoveRoleCommand req, ISender sender) =>
            {
                var result = await sender.Send(req);
                return result.Match(Results.NoContent, error => error.ToHttpResult());
            }).RequireAuthorization();

            group.MapPost("/users/activate", async (ActivateUserCommand req, ISender sender) =>
            {
                var result = await sender.Send(req);
                return result.Match(Results.NoContent, error => error.ToHttpResult());
            }).RequireAuthorization();

            group.MapPut("/users", async (UpdateUserCommand req, ISender sender) =>
            {
                var result = await sender.Send(req);
                return result.Match(Results.NoContent, error => error.ToHttpResult());
            }).RequireAuthorization();

            group.MapPost("/register", RegisterUserAsync)
                    .AllowAnonymous()
                    .WithName("RegisterUser")
                    .WithSummary("Registers a new user through self-service flow")
                    .Produces<RegisterUserResponse>(StatusCodes.Status200OK)
                    .ProducesProblem(StatusCodes.Status400BadRequest)
                    .ProducesProblem(StatusCodes.Status409Conflict);

            //group.MapPost("/users", CreateUserAsync)
            //        .RequireAuthorization("Identity.Users.Create")
            //        .WithName("CreateUser")
            //        .WithSummary("Creates a new user by administrator")
            //        .Produces<CreateUserByAdminResponse>(StatusCodes.Status200OK)
            //        .ProducesProblem(StatusCodes.Status400BadRequest)
            //        .ProducesProblem(StatusCodes.Status403Forbidden)
            //        .ProducesProblem(StatusCodes.Status409Conflict);

            group.MapPost("/users", async (CreateUserByAdminRequest req, ISender sender, CancellationToken ct) =>
            {
                var command = new CreateUserByAdminCommand(
                    Guid.Empty,
                    req.FirstName,
                    req.LastName,
                    req.NationalCode,
                    req.Email,
                    req.MobileNumber,
                    req.UserName,
                    "Active",
                    req.Password,
                    req.ConfirmPassword,
                    req.Roles);

                var result = await sender.Send(command, ct);

                return result.Match(x => Results.Ok(new CreateUserByAdminResponse(x.UserId, x.Email, x.UserName, x.EmailConfirmed)), error => error.ToHttpResult());
            }).RequireAuthorization("Identity.Users.Create");


            return app;
        }

        private static async Task<IResult> RegisterUserAsync(RegisterUserCommand command, ISender sender, CancellationToken cancellationToken)
        {
            var result = await sender.Send(command, cancellationToken);
            return result.Match(Results.Ok, error => error.ToHttpResult());
        }

        private static async Task<IResult> CreateUserAsync(CreateUserByAdminCommand command, ISender sender, CancellationToken cancellationToken)
        {
            var result = await sender.Send(command, cancellationToken);
            return result.Match(Results.Ok, error => error.ToHttpResult());
        }
    }

}
