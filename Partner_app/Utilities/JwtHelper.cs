using System.IdentityModel.Tokens.Jwt;
using System.Linq;

public static class JwtHelper
{
    public static int GetUserId(string token)
    {
        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(token);

        var value = jwt.Claims.FirstOrDefault(x => x.Type == "UserId")?.Value;

        return value != null ? int.Parse(value) : 0;
    }

    public static int GetPropertyId(string token)
    {
        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(token);

        var value = jwt.Claims.FirstOrDefault(x => x.Type == "PROPERTYID")?.Value;

        return value != null ? int.Parse(value) : 0;
    }
}