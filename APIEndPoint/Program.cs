
using APIEndPoint.Hubs;
using ChatApp.BusinessObjects;
using ChatApp.Repositories;
using ChatApp.Services.Interfaces;
using ChatApp.Services.Mappers;
using ChatApp.Services.Services;
using ChatApp.Services.Utilities;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Security.Claims;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace APIEndPoint
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            //Add Repo
            builder.Services.AddScoped<IBaseRepository<Conversation>, BaseRepository<Conversation>>();
            builder.Services.AddScoped<IBaseRepository<ConversationMember>, BaseRepository<ConversationMember>>();
            builder.Services.AddScoped<IBaseRepository<GroupActivityLog>, BaseRepository<GroupActivityLog>>();
            builder.Services.AddScoped<IBaseRepository<User>, BaseRepository<User>>();
            builder.Services.AddScoped<IBaseRepository<UserBlock>, BaseRepository<UserBlock>>();
            builder.Services.AddScoped<IBaseRepository<RefreshToken>, BaseRepository<RefreshToken>>();
            builder.Services.AddScoped<ITokenService, TokenService>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            //Add Services
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IProfileService, ProfileService>();
            builder.Services.AddScoped<TokenProvider>();


            //db context
            builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("ChatDB"))); 

            //add CORS
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy
                        .AllowAnyOrigin()
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });

            // Cấu hình JWT Authentication
            var jwtSettings = builder.Configuration.GetSection("JwtSettings");
            var secretKey = jwtSettings["SecretKey"];

            //JWT Authentication
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
               .AddJwtBearer(o =>
               {
                   o.RequireHttpsMetadata = false;
                   //o.SaveToken = true;
                   o.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                   {
                       ValidateIssuer = true,
                       ValidateAudience = true,
                       ValidateLifetime = true,
                       ValidateIssuerSigningKey = true,
                       ValidIssuer = jwtSettings["Issuer"],
                       ValidAudience = jwtSettings["Audience"],
                       IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!)),
                       ClockSkew = TimeSpan.FromMinutes(5)
                   };

                   o.Events = new JwtBearerEvents
                   {//start
                       OnMessageReceived = context =>
                       {
                           var accessToken = context.Request.Query["access_token"];
                           var path = context.HttpContext.Request.Path;

                           if (!string.IsNullOrEmpty(accessToken)
                               && path.StartsWithSegments("/chatHub")) // 👈 path downstream
                           {
                               context.Token = accessToken;
                           }

                           return Task.CompletedTask;
                       },//end
                       OnAuthenticationFailed = c =>
                       {
                           Console.WriteLine("OnAuthenticationFailed: " + c.Exception.Message);
                           return Task.CompletedTask;
                       },
                       OnTokenValidated = ctx =>
                       {
                           var uid = ctx.Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                      ?? ctx.Principal?.FindFirst("nameid")?.Value
                      ?? ctx.Principal?.FindFirst("sub")?.Value;
                           Console.WriteLine($"[JWT] OK for userId={uid}");
                           return Task.CompletedTask;
                       }

                   };
               });
            //add AutoMapper
            builder.Services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<UserMapper>();
            });


            builder.Services.AddAuthorization();
            

            builder.Services.AddSignalR(options =>
            {
                options.EnableDetailedErrors = true;
                //options.KeepAliveInterval = TimeSpan.FromSeconds(15);
                //options.ClientTimeoutInterval = TimeSpan.FromSeconds(30);
                //options.HandshakeTimeout = TimeSpan.FromSeconds(15);
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }
            app.UseCors("AllowAll");
            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapHub<ChatHub>("/chathub");

            app.MapControllers();

            app.Run();
        }
    }
}
