using Application.DTOs;
using Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _uow;
        private readonly ITokenService _tokenService;

        public AuthService(IUnitOfWork uow, ITokenService tokenService)
        {
            _uow = uow;
            _tokenService = tokenService;
        }

        public async Task<Response<AuthResponseDto>> RegisterAsync(RegisterDto dto)
        {
            var exists = await _uow.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (exists != null) return Response<AuthResponseDto>.Fail("Email already exists", 400);

            using var hmac = new HMACSHA512();

            var user = new AppUser
            {
                FullName = dto.FullName,
                Email = dto.Email.ToLower(),
                PasswordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(dto.Password)),
                PasswordSalt = hmac.Key
            };

            await _uow.Users.AddAsync(user);
            await _uow.CommitAsync();

            var token = _tokenService.CreateToken(user);

            return Response<AuthResponseDto>.Success(new AuthResponseDto
            {
                FullName = user.FullName,
                Email = user.Email,
                Token = token
            });
        }

        public async Task<Response<AuthResponseDto>> LoginAsync(LoginDto dto)
        {
            var user = await _uow.Users.FirstOrDefaultAsync(u => u.Email == dto.Email.ToLower());
            if (user == null) return Response<AuthResponseDto>.Fail("Invalid email", 400);

            using var hmac = new HMACSHA512(user.PasswordSalt);
            var computed = hmac.ComputeHash(Encoding.UTF8.GetBytes(dto.Password));

            if (!computed.SequenceEqual(user.PasswordHash))
                return Response<AuthResponseDto>.Fail("Invalid password", 400);

            return Response<AuthResponseDto>.Success(new AuthResponseDto
            {
                FullName = user.FullName,
                Email = user.Email,
                Token = _tokenService.CreateToken(user)
            });
        }
    }
