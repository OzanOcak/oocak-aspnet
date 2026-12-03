using Microsoft.AspNetCore.Authorization;

namespace oocak_aspnet.Extensions;

public static class AuthorizationExtensions
{
    public static IServiceCollection AddCustomAuthorization(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            // 1. Admin only policies
            options.AddPolicy("view_users", policy => policy.RequireRole("admin", "editor")); // Editor can view users too
            options.AddPolicy("edit_user_role", policy => policy.RequireRole("admin"));
            options.AddPolicy("delete_user", policy => policy.RequireRole("admin"));
            options.AddPolicy("publish_post", policy => policy.RequireRole("admin"));
            options.AddPolicy("unpublish_post", policy => policy.RequireRole("admin"));

            // 2. Shared policies (Admin, Editor, and User)
            // RequireAuthenticatedUser() means ANY logged-in user, regardless of role.
            options.AddPolicy("view_profile", policy => policy.RequireAuthenticatedUser());
            options.AddPolicy("edit_self_user_name", policy => policy.RequireAuthenticatedUser());
            options.AddPolicy("delete_self_user", policy => policy.RequireAuthenticatedUser());
            options.AddPolicy("create_comment", policy => policy.RequireAuthenticatedUser());
            options.AddPolicy("like_comment", policy => policy.RequireAuthenticatedUser());
            options.AddPolicy("delete_comment", policy => policy.RequireAuthenticatedUser());
            options.AddPolicy("edit_comment", policy => policy.RequireAuthenticatedUser());
        });

        return services;
    }
}