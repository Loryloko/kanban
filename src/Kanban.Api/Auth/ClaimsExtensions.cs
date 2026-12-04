using System.Security.Claims;

namespace Kanban.Api.Auth;

public static class ClaimsExtensions
{
    // Legge l'id dell'utente dal token JWT della richiesta corrente.
    public static int GetUserId(this ClaimsPrincipal principal) =>
        int.Parse(principal.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
