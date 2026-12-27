using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace FeeqsBlog.WebUI.Server;

public static class AdminAuthenticationEndpoints
{
    public static IEndpointRouteBuilder MapAdminAuthentication(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/admin/login", (HttpContext context, IAntiforgery antiforgery) =>
        {
            var tokens = antiforgery.GetAndStoreTokens(context);
            var encodedToken = HtmlEncoder.Default.Encode(tokens.RequestToken ?? "");
            var errorMessage = context.Request.Query.ContainsKey("error")
                ? "The username or password was not correct."
                : "";
            var encodedError = HtmlEncoder.Default.Encode(errorMessage);
            var html = $$"""
                <!doctype html>
                <html lang="en">
                <head>
                    <meta charset="utf-8">
                    <meta name="viewport" content="width=device-width, initial-scale=1">
                    <title>Admin sign in - FeeqsBlog</title>
                    <style>
                        :root { color-scheme: light; --ink: #171816; --paper: #f4f1e8; --muted: #686960; --line: #d8d4c7; --accent: #315b45; }
                        * { box-sizing: border-box; }
                        body { min-height: 100vh; display: grid; place-items: center; margin: 0; padding: 24px; background: var(--paper); color: var(--ink); font-family: Georgia, 'Times New Roman', serif; }
                        main { width: min(100%, 420px); padding: 42px; border: 1px solid var(--line); background: rgba(255,255,255,.2); }
                        .brand { margin: 0 0 48px; font: 700 .78rem Arial, sans-serif; letter-spacing: .16em; }
                        .brand strong { color: var(--accent); }
                        .eyebrow, label { font: 700 .68rem Arial, sans-serif; letter-spacing: .14em; text-transform: uppercase; }
                        .eyebrow { color: var(--accent); }
                        h1 { margin: 12px 0 28px; font-size: 2.8rem; font-weight: 500; letter-spacing: -.05em; }
                        label { display: block; margin: 20px 0 8px; }
                        input { width: 100%; min-height: 48px; padding: 12px; border: 1px solid var(--line); background: var(--paper); color: var(--ink); font: 1rem Arial, sans-serif; }
                        input:focus { outline: 2px solid var(--accent); }
                        button { width: 100%; min-height: 48px; margin-top: 26px; border: 0; background: var(--accent); color: white; font: 700 .8rem Arial, sans-serif; cursor: pointer; }
                        .error { min-height: 1.2em; color: #92372f; font: .85rem Arial, sans-serif; }
                        a { color: var(--muted); font: .8rem Arial, sans-serif; }
                    </style>
                </head>
                <body>
                    <main>
                        <p class="brand">FEEQS<strong>BLOG</strong></p>
                        <span class="eyebrow">Admin access</span>
                        <h1>Welcome back.</h1>
                        <p class="error" role="alert">{{encodedError}}</p>
                        <form method="post" action="/admin/login">
                            <input type="hidden" name="__RequestVerificationToken" value="{{encodedToken}}">
                            <label for="username">Username</label>
                            <input id="username" name="username" autocomplete="username" required autofocus>
                            <label for="password">Password</label>
                            <input id="password" name="password" type="password" autocomplete="current-password" required>
                            <button type="submit">Sign in</button>
                        </form>
                        <p><a href="/">Return to the blog</a></p>
                    </main>
                </body>
                </html>
                """;

            return Results.Content(html, "text/html; charset=utf-8");
        }).AllowAnonymous();

        endpoints.MapPost("/admin/login", async (
            HttpContext context,
            IAntiforgery antiforgery,
            IOptions<AdminAuthenticationOptions> options) =>
        {
            try
            {
                await antiforgery.ValidateRequestAsync(context);
            }
            catch (AntiforgeryValidationException)
            {
                return Results.BadRequest("Invalid sign-in request.");
            }

            var form = await context.Request.ReadFormAsync();
            var suppliedUsername = Encoding.UTF8.GetBytes(form["username"].ToString());
            var suppliedPassword = Encoding.UTF8.GetBytes(form["password"].ToString());
            var configuredUsername = Encoding.UTF8.GetBytes(options.Value.Username);
            var configuredPassword = Encoding.UTF8.GetBytes(options.Value.Password);
            var usernameMatches = CryptographicOperations.FixedTimeEquals(suppliedUsername, configuredUsername);
            var passwordMatches = CryptographicOperations.FixedTimeEquals(suppliedPassword, configuredPassword);

            if (!usernameMatches || !passwordMatches)
            {
                return Results.Redirect("/admin/login?error=1");
            }

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, options.Value.Username),
                new Claim(ClaimTypes.Role, "Admin")
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await context.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity));

            return Results.Redirect("/admin");
        })
        .AllowAnonymous()
        .RequireRateLimiting("admin-login");

        endpoints.MapPost("/admin/logout", async (HttpContext context, IAntiforgery antiforgery) =>
        {
            try
            {
                await antiforgery.ValidateRequestAsync(context);
            }
            catch (AntiforgeryValidationException)
            {
                return Results.BadRequest("Invalid sign-out request.");
            }

            await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Results.Redirect("/");
        }).RequireAuthorization("AdminOnly");

        return endpoints;
    }
}
