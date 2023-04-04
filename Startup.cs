using AspNetCoreRateLimit;
using BotDetect.Web;
using CClub.API.Models;
using CClub.API.Services;
using CCLUB.API.HubPoint;
using CCLUB.API.Logic;
using CCLUB.API.QueryResolver;
using CCLUB.API.Services;
using DinkToPdf;
using DinkToPdf.Contracts;
//using HotChocolate.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;


namespace CCLUB.API
{
    public class Startup
    {
        public string message = "";
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
            StaticConfig = configuration;


        }

        public IConfiguration Configuration { get; }
        public static IConfiguration StaticConfig { get; private set; }



        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {


            //services.AddDbContext<AppIdentityDbContext>(options =>  options.UseSqlServer(Configuration["ConnectionStrings:DefaultConnection"]));

            //services.AddDbContext<TasksDbContext>(options => options.UseSqlServer(Configuration.GetConnectionString("TasksDbConnectionString")));
            ////SAMPLE TO CROS
            //services.AddCors(c =>
            //{
            //    c.AddPolicy("AllowOrigin", options => options.WithOrigins("https://localhost:44342"));
            //});


            //services.AddAuthorization(options =>
            //{

            //    options.AddPolicy("Over18",
            //        policy => policy.Requirements.Add(new Authorization.ShouldNotBlocked()));
            //});

            // Add a new Policy with requirement to check for Admin

            #region RateLimitation
            services.AddMemoryCache();
            services.Configure<IpRateLimitOptions>(options =>
            {
                options.EnableEndpointRateLimiting = true;
                options.StackBlockedRequests = false;
                options.HttpStatusCode = 429;
                options.RealIpHeader = "X-Real-IP";
                options.ClientIdHeader = "X-ClientId";
                options.GeneralRules = new List<RateLimitRule>
                {  new RateLimitRule
                    {
                        Endpoint = "*",
                        Period = "2s",
                        Limit = 100,
                    },
                    new RateLimitRule
                    {
                        Endpoint = "POST:/login/sendconfirmation",
                        Period = "10s",
                        Limit = 2,
                    },
                    new RateLimitRule
                    {
                        Endpoint = "POST:/api/token",
                        Period = "10s",
                        Limit = 5,
                    }
                };
            });
            services.AddSingleton<IIpPolicyStore, MemoryCacheIpPolicyStore>();
            services.AddSingleton<IRateLimitCounterStore, MemoryCacheRateLimitCounterStore>();
            services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();
            services.AddSingleton<IProcessingStrategy, AsyncKeyLockProcessingStrategy>();
            services.AddInMemoryRateLimiting();
            #endregion

            services.AddHttpContextAccessor();


            services.AddSingleton<IAuthorizationHandler, Attributes.ShouldNotBlockedRequirementHandler>();

            #region Localization

            //services.AddSingleton<LanguageService>();
            services.AddLocalization(options => options.ResourcesPath = "Resources/Localize");
            services.AddMvc().AddViewLocalization().AddDataAnnotationsLocalization(options =>
            {
                options.DataAnnotationLocalizerProvider = (type, factory) =>
                {
                    var assemblyName = new AssemblyName(typeof(SharedResource).GetTypeInfo().Assembly.FullName);
                    return factory.Create("ShareResource", assemblyName.Name);
                };
            });
            services.Configure<RequestLocalizationOptions>(options =>
            {
                var supportedCultures = new List<CultureInfo> {
                    new CultureInfo("fa-IR"),
                    new CultureInfo("en-US")
                };
                options.DefaultRequestCulture = new RequestCulture(culture: "fa-IR", uiCulture: "fa-IR");
                options.SupportedCultures = supportedCultures;
                options.SupportedUICultures = supportedCultures;
                options.RequestCultureProviders.Insert(0, new QueryStringRequestCultureProvider());
            });
            #endregion

            //services.AddTransient<IAuthService, AuthService>();
            services.AddTransient<IBaseInfoService, BaseInfoService>();
            services.AddTransient<ITokenService, TokenService>();
            services.AddTransient<ILoginService, LoginService>();


            //app.UseExceptionHandler("/error"); // <----- Add this
            //app.UseEndpoints(endpoints => endpoints.MapControllers());

            // TOKEN Authentication
            services.Configure<AuthOption>(Configuration.GetSection("AuthOptions"));
            var authOptions = Configuration.GetSection("AuthOptions").Get<AuthOption>();


            services.AddAuthentication(options =>
            {



                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                //options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.Challenge = "Bearer";
                options.SaveToken = true;


                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    RequireExpirationTime = true,
                    ValidIssuer = authOptions.Issuer,
                    ValidAudience = authOptions.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(authOptions.SecureKey)),


                };
                options.Events = new JwtBearerEvents
                {

                    OnAuthenticationFailed = ctx =>
                    {
                        ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        message += "From OnAuthenticationFailed:\n";
                        message += FlattenException(ctx.Exception);
                        return Task.CompletedTask;
                    },

                    OnChallenge = ctx =>
                    {
                        message += "From OnChallenge:\n";
                        ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        ctx.Response.ContentType = "text/plain";
                        return ctx.Response.WriteAsync(message);

                    },

                    OnMessageReceived = ctx =>
                    {
                        message = "From OnMessageReceived:\n";
                        ctx.Request.Headers.TryGetValue("Authorization", out var BearerToken);
                        if (BearerToken.Count == 0)
                            BearerToken = "no Bearer token sent\n";
                        message += "Authorization Header sent: " + BearerToken + "\n";
                        return Task.CompletedTask;

                    },

                    OnTokenValidated = ctx =>
                    {
                        Debug.WriteLine("token: " + ctx.SecurityToken.ToString());
                        return Task.CompletedTask;
                    }
                };



            });


            services.AddAuthorization(config =>
            {

                // Add a new Policy with requirement to check for Blocked User
                config.AddPolicy("ShouldNotBlocked", options =>
                {
                    options.RequireAuthenticatedUser();
                    options.AuthenticationSchemes.Add(
                            JwtBearerDefaults.AuthenticationScheme);
                    options.Requirements.Add(new Attributes.ShouldNotBlockedRequirement());
                });
            });

            //------------


            services.AddMvc();

            services.AddCors(c =>
            {
                c.AddPolicy("AllowOrigin", options => options.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());

                // c.AddPolicy("AllowOrigin", options => options.WithOrigins("http://localhost:44821/").AllowAnyHeader().AllowAnyMethod().AllowCredentials());
            });

            services.AddVersionedApiExplorer(setup =>
            {
                setup.GroupNameFormat = "'v'VVV";
                setup.SubstituteApiVersionInUrl = true;
            });
            services.AddEndpointsApiExplorer();


            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });
                c.EnableAnnotations();


            });
            // If using IIS:
            services.Configure<IISServerOptions>(options =>
            {
                options.AllowSynchronousIO = true;
            });

            services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));

            services.AddControllers();
            services.AddSignalR();
            services.AddSingleton<IUserIdProvider, CustomUserIdProvider>();
            // Comment the next line if your app is running on the .NET Core 2.0
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();


            services.AddApiVersioning(opt =>
            {
                opt.DefaultApiVersion = new Microsoft.AspNetCore.Mvc.ApiVersion(1, 0);
                opt.AssumeDefaultVersionWhenUnspecified = true;
                opt.ReportApiVersions = true;
                opt.ApiVersionReader = ApiVersionReader.Combine(new UrlSegmentApiVersionReader(),
                                                                new HeaderApiVersionReader("x-api-version"),
                                                                new MediaTypeApiVersionReader("x-api-version"));
            });


            services.AddGraphQLServer()
                 .AddAuthorization()
            .AddQueryType<GraphQuery>();


            services.AddErrorFilter<GraphQLErrorFilter>();


        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            //app.UseCors(options => options.WithOrigins("https://localhost:44342"));

            //app.UseCors(options => options.AllowAnyOrigin());

            app.UseForwardedHeaders(new ForwardedHeadersOptions
            {
                ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
            });

            app.UseMiddleware<IpBlockMiddelware>();




            app.UseSwagger();
            //app.UseSwaggerUI(c =>
            //{
            //    //c.SwaggerEndpoint("/app/swagger/v1/swagger.json", "My API V1");

            //    c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");

            //});


            app.UseRequestLocalization(app.ApplicationServices.GetRequiredService<IOptions<RequestLocalizationOptions>>().Value);

            app.UseIpRateLimiting();
            app.UseHttpsRedirection();
            app.UseRouting();




            if (env.IsDevelopment())
            {

                app.UseDeveloperExceptionPage();
                app.UseSwaggerUI(c =>
                {
                    //  c.SwaggerEndpoint("/app/swagger/v1/swagger.json", "My API V1");

                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");

                });



            }
            else
            {


                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/app/swagger/v1/swagger.json", "My API V1");

                    //c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");

                });


            }

            //------CORS
            app.UseCors("AllowOrigin");

            // global cors policy
            app.UseCors(x => x
                .AllowAnyMethod()
                .AllowAnyHeader()
                .SetIsOriginAllowed(origin => true) // allow any origin
                                                    // .WithOrigins("https://localhost:44325")
                .AllowCredentials()); // allow credentials


            app.UseAuthentication();
            app.UseAuthorization();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapGraphQL("/api/endpoint");
                endpoints.MapControllers();

                endpoints.MapHub<MessageHub>("/hubs/message");
            });



            // configure your application pipeline to use SimpleCaptcha middleware
            app.UseSimpleCaptcha(Configuration.GetSection("BotDetect"));





            //  var task = CCLUB.API.Logic.IPGClient.SendVerificationCode("0069836541", "09125608740");
            // var result = task.WaitAndUnwrapException();


            //   CCLUB.API.Logic.IPGClient.SendVerificationCode("0069836541", "09125608740");

            //  CCLUB.API.Logic.IPGClient.FireProcess("0069836541", "09125608740","89108");





        }

        public static string FlattenException(Exception exception)
        {
            var stringBuilder = new StringBuilder();

            while (exception != null)
            {
                stringBuilder.AppendLine(exception.Message);
                stringBuilder.AppendLine(exception.StackTrace);

                exception = exception.InnerException;
            }
            return stringBuilder.ToString();
        }
    }
}