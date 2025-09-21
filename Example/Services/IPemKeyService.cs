using Microsoft.IdentityModel.Tokens;

namespace Example.Services;

public interface IPemKeyService
{
    public RsaSecurityKey GetPublicKey();
}