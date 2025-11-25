using BomgadoPrice.EntityFrameworkCore;
using BomgadoPrice.Localization;
using BomgadoPrice.MultiTenancy;
using BomgadoPrice.Scraper.ImigrantesBebidas.Application;
using BomgadoPrice.Scraper.ImigrantesBebidas.Application.Contracts.DTOs;
using BomgadoPrice.Web.Extensions;
using BomgadoPrice.Web.Menus;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using OpenIddict.Validation.AspNetCore;
using Quartz;
using Quartz.Spi;
using System;
using System.IO;
using Volo.Abp;
using Volo.Abp.Account.Web;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.AspNetCore.Mvc.AntiForgery;
using Volo.Abp.AspNetCore.Mvc.Localization;
using Volo.Abp.AspNetCore.Mvc.UI;
using Volo.Abp.AspNetCore.Mvc.UI.Bootstrap;
using Volo.Abp.AspNetCore.Mvc.UI.Bundling;
using Volo.Abp.AspNetCore.Mvc.UI.MultiTenancy;
using Volo.Abp.AspNetCore.Mvc.UI.Theme.Basic;
using Volo.Abp.AspNetCore.Mvc.UI.Theme.Basic.Bundling;
using Volo.Abp.AspNetCore.Mvc.UI.Theme.Shared;
using Volo.Abp.AspNetCore.Serilog;
using Volo.Abp.Autofac;
using Volo.Abp.BackgroundJobs.Quartz;
using Volo.Abp.BackgroundWorkers.Quartz;
using Volo.Abp.FeatureManagement;
using Volo.Abp.Identity.Web;
using Volo.Abp.Localization;
using Volo.Abp.Mapperly;
using Volo.Abp.Modularity;
using Volo.Abp.OpenIddict;
using Volo.Abp.PermissionManagement.Web;
using Volo.Abp.Quartz;
using Volo.Abp.Security.Claims;
using Volo.Abp.SettingManagement.Web;
using Volo.Abp.Swashbuckle;
using Volo.Abp.TenantManagement.Web;
using Volo.Abp.UI;
using Volo.Abp.UI.Navigation;
using Volo.Abp.UI.Navigation.Urls;
using Volo.Abp.VirtualFileSystem;


namespace BomgadoPrice.Web;

[DependsOn(
    typeof(BomgadoPriceHttpApiModule),
    typeof(BomgadoPriceApplicationModule),
    typeof(BomgadoPriceEntityFrameworkCoreModule),
    typeof(AbpAutofacModule),
    typeof(AbpIdentityWebModule),
    typeof(AbpSettingManagementWebModule),
    typeof(AbpAccountWebOpenIddictModule),
    typeof(AbpAspNetCoreMvcUiBasicThemeModule),
    typeof(AbpTenantManagementWebModule),
    typeof(AbpAspNetCoreSerilogModule),
    typeof(AbpSwashbuckleModule)
    )]
[DependsOn(
    typeof(AbpBackgroundWorkersQuartzModule),
    typeof(AbpBackgroundJobsQuartzModule),
    typeof(BomgadoPriceScraperImigrantesBebidasApplicationModule))]
    public class BomgadoPriceWebModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        var hostingEnvironment = context.Services.GetHostingEnvironment();
        var configuration = context.Services.GetConfiguration();

        context.Services.PreConfigure<AbpMvcDataAnnotationsLocalizationOptions>(options =>
        {
            options.AddAssemblyResource(
                typeof(BomgadoPriceResource),
                typeof(BomgadoPriceDomainModule).Assembly,
                typeof(BomgadoPriceDomainSharedModule).Assembly,
                typeof(BomgadoPriceApplicationModule).Assembly,
                typeof(BomgadoPriceApplicationContractsModule).Assembly,
                typeof(BomgadoPriceWebModule).Assembly
            );
        });

        PreConfigure<OpenIddictBuilder>(builder =>
        {
            builder.AddValidation(options =>
            {
                options.AddAudiences("BomgadoPrice");
                options.UseLocalServer();
                options.UseAspNetCore();
            });
        });

        PreConfigure<AbpQuartzOptions>(options =>
        {
            options.Configurator = configure =>
            {
                configure.UsePersistentStore(storeOptions =>
                {
                    storeOptions.UseProperties = true;
                    storeOptions.UseNewtonsoftJsonSerializer();
                    storeOptions.UseSqlServer(configuration.GetConnectionString("Default")!);
                    storeOptions.UseClustering(c =>
                    {
                        c.CheckinMisfireThreshold = TimeSpan.FromSeconds(20);
                        c.CheckinInterval = TimeSpan.FromSeconds(10);
                    });
                });
            };
        });

        if (!hostingEnvironment.IsDevelopment())
        {
            PreConfigure<AbpOpenIddictAspNetCoreOptions>(options =>
            {
                options.AddDevelopmentEncryptionAndSigningCertificate = false;
            });

            PreConfigure<OpenIddictServerBuilder>(serverBuilder =>
            {
                serverBuilder.AddProductionEncryptionAndSigningCertificate("openiddict.pfx", "8c082192-0aef-4fe0-a02c-8b8100af81ae");
            });
        }
    }

    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        var hostingEnvironment = context.Services.GetHostingEnvironment();
        var configuration = context.Services.GetConfiguration();

        ConfigureAuthentication(context);
        ConfigureUrls(configuration);
        ConfigureBundles();
        ConfigureVirtualFileSystem(hostingEnvironment);
        ConfigureNavigationServices();
        ConfigureAutoApiControllers();
        ConfigureSwaggerServices(context.Services);

        Configure<AbpAntiForgeryOptions>(options =>
        {
            options.AutoValidateFilter = type => !type.FullName!.StartsWith("SilkierQuartz.Controllers");
        });

        context.Services.AddMapperlyObjectMapper<BomgadoPriceWebModule>();
    }

    private void ConfigureAuthentication(ServiceConfigurationContext context)
    {
        context.Services.ForwardIdentityAuthenticationForBearer(OpenIddictValidationAspNetCoreDefaults.AuthenticationScheme);
        context.Services.Configure<AbpClaimsPrincipalFactoryOptions>(options =>
        {
            options.IsDynamicClaimsEnabled = true;
        });
    }

    private void ConfigureUrls(IConfiguration configuration)
    {
        Configure<AppUrlOptions>(options =>
        {
            options.Applications["MVC"].RootUrl = configuration["App:SelfUrl"];
        });
    }

    private void ConfigureBundles()
    {
        Configure<AbpBundlingOptions>(options =>
        {
            options.StyleBundles.Configure(
                BasicThemeBundles.Styles.Global,
                bundle =>
                {
                    bundle.AddFiles("/global-styles.css");
                }
            );
        });
    }

    private void ConfigureVirtualFileSystem(IWebHostEnvironment hostingEnvironment)
    {
        if (hostingEnvironment.IsDevelopment())
        {
            Configure<AbpVirtualFileSystemOptions>(options =>
            {
                options.FileSets.ReplaceEmbeddedByPhysical<BomgadoPriceDomainSharedModule>(Path.Combine(hostingEnvironment.ContentRootPath, $"..{Path.DirectorySeparatorChar}BomgadoPrice.Domain.Shared"));
                options.FileSets.ReplaceEmbeddedByPhysical<BomgadoPriceDomainModule>(Path.Combine(hostingEnvironment.ContentRootPath, $"..{Path.DirectorySeparatorChar}BomgadoPrice.Domain"));
                options.FileSets.ReplaceEmbeddedByPhysical<BomgadoPriceApplicationContractsModule>(Path.Combine(hostingEnvironment.ContentRootPath, $"..{Path.DirectorySeparatorChar}BomgadoPrice.Application.Contracts"));
                options.FileSets.ReplaceEmbeddedByPhysical<BomgadoPriceApplicationModule>(Path.Combine(hostingEnvironment.ContentRootPath, $"..{Path.DirectorySeparatorChar}BomgadoPrice.Application"));
                options.FileSets.ReplaceEmbeddedByPhysical<BomgadoPriceWebModule>(hostingEnvironment.ContentRootPath);
            });
        }
    }

    private void ConfigureNavigationServices()
    {
        Configure<AbpNavigationOptions>(options =>
        {
            options.MenuContributors.Add(new BomgadoPriceMenuContributor());
        });
    }

    private void ConfigureAutoApiControllers()
    {
        Configure<AbpAspNetCoreMvcOptions>(options =>
        {
            options.ConventionalControllers.Create(typeof(BomgadoPriceApplicationModule).Assembly);
        });
    }

    private void ConfigureSwaggerServices(IServiceCollection services)
    {
        services.AddAbpSwaggerGen(
            options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo { Title = "BomgadoPrice API", Version = "v1" });
                options.DocInclusionPredicate((docName, description) => true);
                options.CustomSchemaIds(type => type.FullName);
            }
        );
    }

    public override async void OnApplicationInitialization(ApplicationInitializationContext context)
    {
        var app = context.GetApplicationBuilder();
        var env = context.GetEnvironment();
        var logger = context.ServiceProvider.GetRequiredService<ILogger<BomgadoPriceWebModule>>();

        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseAbpRequestLocalization();

        if (!env.IsDevelopment())   
        {
            app.UseErrorPage();
        }

        app.UseCorrelationId();
        app.MapAbpStaticAssets();
        app.UseRouting();
        app.UseAuthentication();
        app.UseAbpOpenIddictValidation();

        if (MultiTenancyConsts.IsEnabled)
        {
            app.UseMultiTenancy();
        }

        app.UseUnitOfWork();
        app.UseDynamicClaims();
        app.UseAuthorization();

        app.UseSwagger();
        app.UseAbpSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "BomgadoPrice API");
        });

        app.UseAuditing();
        app.UseAbpSerilogEnrichers();
        app.UseAbpSilkierQuartz();
        app.UseConfiguredEndpoints(endpoints =>
        {
            endpoints.MapAbpSilkierQuartz();
        });

        var schedulerFactory = context.ServiceProvider.GetRequiredService<ISchedulerFactory>();
        var scheduler = await schedulerFactory.GetScheduler();
        // O ABP.IO já configura o JobFactory para você, então não precisa fazer isso manualmente.
        // scheduler.JobFactory = context.ServiceProvider.GetRequiredService<IJobFactory>(); // Não é necessário com AbpBackgroundJobsQuartzModule

        // Definir o Job
        IJobDetail job = JobBuilder.Create<ImigrantesBebidasProductScrapingJob>()
            .WithIdentity("ImigrantesBebidasScrapingJob", "ScrapingGroup")
            .Build();

        // Definir o Trigger (exemplo: a cada 5 minutos)
        ITrigger trigger = TriggerBuilder.Create()
            .WithIdentity("ImigrantesBebidasScrapingTrigger", "ScrapingGroup")
            .StartNow() // Inicia imediatamente
            .WithSimpleSchedule(x => x
                .WithIntervalInMinutes(5) // Executa a cada 5 minutos
                .RepeatForever()) // Repete indefinidamente
            .ForJob(job)
            .Build();

        // Adicionar argumentos ao JobDataMap
        var jobArgs = new ImigrantesBebidasProductScrapingJobArgsDto
        {
            ProductUrl = "https://www.imigrantesbebidas.com.br/vinho-tinto-casillero-del-diablo-cabernet-sauvignon-750ml-p10915",
            SaveImagePath = Path.Combine(env.ContentRootPath, "ScrapedImages")
        };
        job.JobDataMap["Args"] = JsonConvert.SerializeObject(jobArgs);
        
        await scheduler.ScheduleJob(job, trigger);
        await scheduler.Start(); // Inicia o scheduler

        logger.LogInformation("Job de scraping da Imigrantes Bebidas agendado e iniciado.");
    }
}

