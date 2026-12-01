using System.ComponentModel.DataAnnotations;

namespace AspireBackend.Api.Shared.Authentication;

public class ScalarAuthOptions
{
    public const string SectionName = "Scalar";

    [Required]
    public string ClientId {get; set;} = string.Empty;

    [Required]
    public string AuthorizationUrl {get; set;} = string.Empty;

    [Required]
    public string TokenUrl {get; set;} = string.Empty;

    [Required]
    public List<string> ApiScopes {get; set;} = [];
}