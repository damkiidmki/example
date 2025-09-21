namespace Example;

public class JWTSettings
{
    public string PublicKey {get; set;}

    public string Issuer { get; set; }

    public string Audience { get; set; }

    public int TokenValidityPeriod { get; set; }
}