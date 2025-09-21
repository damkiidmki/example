using System.Security.Cryptography;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Example.Services;

public class PemKeyService : IPemKeyService
{
    private readonly Lazy<RsaSecurityKey> _publicKey;

    public PemKeyService(IOptions<JWTSettings> option)
    {
        _publicKey = new Lazy<RsaSecurityKey>(() => LoadKey(option.Value.PublicKey));
    }
    
    public RsaSecurityKey GetPublicKey() => _publicKey.Value;

    private RsaSecurityKey LoadKey(string relativePath)
    {
        var fullPath = Path.Combine(Directory.GetCurrentDirectory(), relativePath);
        
        if (!File.Exists(fullPath))
        {
            throw new FileNotFoundException($"Key file not found: {fullPath}");
        }

        var pemContent = File.ReadAllText(fullPath);
        
        var rsa = RSA.Create();
        rsa.ImportFromPem(pemContent);
        return new RsaSecurityKey(rsa);
    }
}
