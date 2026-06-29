using System.Text;
using System.Security.Claims;
using HRMangment.Api.Data_Base;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;

namespace HRMangment.Api.Authentication
{
    public class JwtProvider : IJwtProvider
    {
        private readonly JwtOptions _options;

        public JwtProvider(IOptions<JwtOptions> options)
        {
            _options = options.Value;
        }

        #region Token Generation

        public (string token, int expiresIn) GenerateToken(AdminUser user)
        {
            var claims = new List<Claim>
            {
                // لازم string
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(JwtRegisteredClaimNames.Email, user.Email)
                // لو حابب تحط Claim لحاجة تانية زى IsActive: new Claim("is_active", user.IsActive.ToString().ToLower())
            };

            var keyBytes = Encoding.UTF8.GetBytes(_options.key);
            var symmetricSecurityKey = new SymmetricSecurityKey(keyBytes);
            var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);

            var expires = DateTime.UtcNow.AddMinutes(_options.expiryMinutes);

            var token = new JwtSecurityToken(
                issuer: _options.issuer,
                audience: _options.audience,
                claims: claims,
                expires: expires,
                signingCredentials: signingCredentials
            );

            var jwtString = new JwtSecurityTokenHandler().WriteToken(token);

            // لو حابب ترجع عدد الدقايق بس
            return (token: jwtString, expiresIn: _options.expiryMinutes);
        }

        public string GenerateTempToken(Guid userId, TimeSpan expiry)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString())
            };

            var keyBytes = Encoding.UTF8.GetBytes(_options.key);
            var symmetricSecurityKey = new SymmetricSecurityKey(keyBytes);
            var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _options.issuer,
                audience: _options.audience,
                claims: claims,
                expires: DateTime.UtcNow.Add(expiry),
                signingCredentials: signingCredentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        #endregion Token Generation

        #region Token Validation

        public string? ValidateToken(string token)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var keyBytes = Encoding.UTF8.GetBytes(_options.key);
            var symmetricSecurityKey = new SymmetricSecurityKey(keyBytes);

            try
            {
                var principal = tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    IssuerSigningKey = symmetricSecurityKey,
                    ValidateIssuerSigningKey = true,

                    ValidateIssuer = true,
                    ValidIssuer = _options.issuer,

                    ValidateAudience = true,
                    ValidAudience = _options.audience,

                    ClockSkew = TimeSpan.Zero
                }, out _);

                // نرجّع الـ Id كـ string
                return principal.FindFirstValue(ClaimTypes.NameIdentifier);
            }
            catch
            {
                return null;
            }
        }

        #endregion Token Validation
    }
}