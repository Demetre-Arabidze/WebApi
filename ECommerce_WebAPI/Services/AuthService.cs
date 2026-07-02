using ECommerce_WebAPI.Data;
using ECommerce_WebAPI.Exceptions;
using ECommerce_WebAPI.Models.Authentication;
using ECommerce_WebAPI.Services.Cotracts;
using MapsterMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ECommerce_WebAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IMapper _mapper;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        private readonly IEmailService _emailService;

        private const string _adminRole = "Admin";
        private const string _supplierRole = "Supplier";
        private const string _confirmEmailTitle = "Email Confirm";

        public AuthService(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IMapper mapper,
            IEmailService emailService,
            IJwtTokenGenerator jwtTokenGenerator)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
            _mapper = mapper;
            _emailService = emailService;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<LoginResponseDto> LoginAsync(LoginRequestDto loginRequestDto)
        {
            var user = await _context.ApplicationUsers
                .FirstOrDefaultAsync(x =>
                    x.UserName.ToLower().Trim() ==
                    loginRequestDto.UserName.ToLower().Trim());

            if (user == null)
                throw new BadRequestException("User with provided credentials not found");

            if (!user.EmailConfirmed)
                throw new UnauthorizedException("Account is not activated. Check email.");

            var isValid = await _userManager.CheckPasswordAsync(user, loginRequestDto.Password);

            if (!isValid)
                throw new BadRequestException("Username or Password is incorrect");

            var roles = await _userManager.GetRolesAsync(user);
            var token = _jwtTokenGenerator.GenerateToken(user, roles);

            return new LoginResponseDto
            {
                AccessToken = token
            };
        }

        public async Task<string> RegisterAdminAsync(
            RegistrationRequestDto registrationRequestDto,
            string accountConfirmationUrl = null)
        {
            ApplicationUser user = _mapper.Map<ApplicationUser>(registrationRequestDto);

            user.EmailConfirmed = false;
            user.LockoutEnabled = false;
            user.LockoutEnd = null;

            IdentityResult result = await _userManager.CreateAsync(user, registrationRequestDto.Password);

            if (!result.Succeeded)
                throw new BadRequestException(result.Errors.First().Description);

            var userToReturn = await _context.ApplicationUsers
                .FirstOrDefaultAsync(x =>
                    x.Email.ToLower() == registrationRequestDto.Email.ToLower());

            if (userToReturn == null)
                throw new Exception("User was created but could not be retrieved");

            if (!await _roleManager.RoleExistsAsync(_adminRole))
                await _roleManager.CreateAsync(new IdentityRole(_adminRole));

            await _userManager.AddToRoleAsync(userToReturn, _adminRole);

            var confirmationToken = await _userManager.GenerateEmailConfirmationTokenAsync(userToReturn);

            var confirmationUrl =
                $"{accountConfirmationUrl}?userId={Uri.EscapeDataString(userToReturn.Id)}&token={Uri.EscapeDataString(confirmationToken)}";

            var emailResult = await _emailService.Send(
                userToReturn.Email,
                _confirmEmailTitle,
                $@"
                    <h2>Account Activation</h2>
                    <p>Click below to activate your account:</p>
                    <a href=""{confirmationUrl}"">Activate Account</a>"
            );

            if (!emailResult.success)
                throw new Exception(emailResult.error.Message);

            return userToReturn.Id;
        }

        public async Task<string> RegisterSupplierAsync(
            RegistrationRequestDto registrationRequestDto,
            string accountConfirmationUrl = null)
        {
            ApplicationUser user = _mapper.Map<ApplicationUser>(registrationRequestDto);

            user.EmailConfirmed = false;
            user.LockoutEnabled = false;
            user.LockoutEnd = null;

            IdentityResult result = await _userManager.CreateAsync(user, registrationRequestDto.Password);

            if (!result.Succeeded)
                throw new BadRequestException(result.Errors.First().Description);

            var userToReturn = await _context.ApplicationUsers
                .FirstOrDefaultAsync(x =>
                    x.Email.ToLower() == registrationRequestDto.Email.ToLower());

            if (userToReturn == null)
                throw new Exception("User was created but could not be retrieved");

            if (!await _roleManager.RoleExistsAsync(_supplierRole))
                await _roleManager.CreateAsync(new IdentityRole(_supplierRole));

            await _userManager.AddToRoleAsync(userToReturn, _supplierRole);

            var confirmationToken = await _userManager.GenerateEmailConfirmationTokenAsync(userToReturn);

            var confirmationUrl =
                $"{accountConfirmationUrl}?userId={Uri.EscapeDataString(userToReturn.Id)}&token={Uri.EscapeDataString(confirmationToken)}";

            var emailResult = await _emailService.Send(
                userToReturn.Email,
                _confirmEmailTitle,
                $@"
                    <h2>Account Activation</h2>
                    <p>Click below to activate your account:</p>
                    <a href=""{confirmationUrl}"">Activate Account</a>"
            );

            if (!emailResult.success)
                throw new Exception(emailResult.error.Message);

            return userToReturn.Id;
        }


        public async Task ConfirmEmailAsync(string userId, string token)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(token))
                throw new BadRequestException("User id and token are required");

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                throw new BadRequestException("User not found");

            var result = await _userManager.ConfirmEmailAsync(user, token);

            if (!result.Succeeded)
                throw new BadRequestException(result.Errors.First().Description);

            await _userManager.SetLockoutEnabledAsync(user, true);
            await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.Now);
            await _userManager.ResetAccessFailedCountAsync(user);
        }
    }
}