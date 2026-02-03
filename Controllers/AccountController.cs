using Market.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Market.Models;
using System.Threading.Tasks;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;


namespace Market.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<Account> userManager;
        private readonly IConfiguration config;

        public AccountController(UserManager<Account> UserManager,IConfiguration config)
        {
            userManager = UserManager;
            this.config = config;
        }
        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterDto UserFromRequest)
        {
            if (ModelState.IsValid)
            {
                Account user = new Account();
                {
                    user.UserName = UserFromRequest.Email;
                    user.Frist = UserFromRequest.Frist;

                    user.Last = UserFromRequest.Last;
                    user.Phone = UserFromRequest.Phone;
                    user.Age = UserFromRequest.Age;
                    user.Email = UserFromRequest.Email;
                }
                ;

                IdentityResult result = await userManager.CreateAsync(user, UserFromRequest.Password);
                if (result.Succeeded)
                {
                    return Ok("Create");
                }
                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError("Password", item.Description);

                }

            }
            return BadRequest(ModelState);
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDto userFRomRequest)
        {
            if (ModelState.IsValid)
            {
                Account userFromDb = await userManager.FindByEmailAsync(userFRomRequest.Email);
                if (userFromDb != null)
                {
                    bool found = await userManager.CheckPasswordAsync(userFromDb, userFRomRequest.Password);
                    if (found == true)
                    {
                        List<Claim> UserClaims = new List<Claim>();
                        UserClaims.Add(new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString()));
                        UserClaims.Add(new Claim(ClaimTypes.NameIdentifier, userFromDb.Id));
                        UserClaims.Add(new Claim(ClaimTypes.Name, userFromDb.UserName));

                        var UserRoes = await userManager.GetRolesAsync(userFromDb);
                        foreach (var roleNAme in UserRoes)
                        {
                            UserClaims.Add(new Claim(ClaimTypes.Role, roleNAme));

                        }
                        var signInKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["JWT:SecritKey"]));

                        SigningCredentials signingCred =
                            new SigningCredentials(signInKey, SecurityAlgorithms.HmacSha256);

                        JwtSecurityToken Mytoken = new JwtSecurityToken(                           
                            issuer:config["JWT:IssuerIP"],
                            audience: config["JWT:AudienceIP"],
                            expires: DateTime.Now.AddHours(1),
                            claims: UserClaims,
                            signingCredentials: signingCred

                            );
                        return Ok(new { 
                        
                        token = new JwtSecurityTokenHandler().WriteToken(Mytoken),
                            expiration = Mytoken.ValidTo



                        }






                            );

                    }

                    ModelState.AddModelError("Username", "Username OR Password Invalid");
                }
               
            }
            return BadRequest(ModelState);

        }
    }
}
