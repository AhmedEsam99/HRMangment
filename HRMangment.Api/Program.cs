using HRMangment.Api.Settings;
using System.Text.Json.Serialization;
using HRMangment.Api.Services.Mailing;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace HRMangment.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Services
            builder.Services.AddControllers();
            builder.Services.AddOpenApi();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddDependencies(builder.Configuration);

            builder.Services.Configure<MailSettings>(
                builder.Configuration.GetSection("MailSettings"));
            builder.Services.AddTransient<IEmailSender, MailService>();
            builder.Services.AddControllers()
    .AddJsonOptions(o =>
    {
        o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

            ////// ✅ مهم مع الـ reverse proxy
            //builder.Services.Configure<ForwardedHeadersOptions>(options =>
            //{
            //    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            //    // اختياري: لو الاستضافة بتعمل strip للـ headers
            //    options.KnownNetworks.Clear();
            //    options.KnownProxies.Clear();
            //});

            var app = builder.Build();

            // ✅ لازم ييجي بدري
            //app.UseForwardedHeaders();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "HRMangment API v1");
                });
            }

            app.UseCors("AllowAll");

            app.UseHttpsRedirection();

            app.UseStaticFiles();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();
            app.Run();
        }
    }
}