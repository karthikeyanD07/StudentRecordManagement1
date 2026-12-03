using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using StudentRecords.Application;

namespace StudentRecords.Api.Security;
public sealed class JwtTokenIssuer(IConfiguration config,IClock clock):ITokenIssuer {
 public LoginResult Issue(UserAccount user) {
  var now=clock.UtcNow;var expiry=now.AddMinutes(20);var issuer=config["Jwt:Issuer"]!;var audience=config["Jwt:Audience"]!;
  var key=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:SigningKey"]!));
  var claims=new[]{new Claim(JwtRegisteredClaimNames.Sub,user.UserId.ToString(System.Globalization.CultureInfo.InvariantCulture)),new Claim(JwtRegisteredClaimNames.Email,user.Email),new Claim("role",user.Designation),new Claim(JwtRegisteredClaimNames.Iat,new DateTimeOffset(now).ToUnixTimeSeconds().ToString(),ClaimValueTypes.Integer64),new Claim(JwtRegisteredClaimNames.Jti,Convert.ToHexString(RandomNumberGenerator.GetBytes(16)))};
  var token=new JwtSecurityToken(issuer,audience,claims,now,expiry,new SigningCredentials(key,SecurityAlgorithms.HmacSha256));
  return new(new JwtSecurityTokenHandler().WriteToken(token),"Bearer",expiry,new AuthUser(user.UserId,user.Name,user.Email,user.Designation));
 }
}
