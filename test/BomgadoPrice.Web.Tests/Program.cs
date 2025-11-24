using Microsoft.AspNetCore.Builder;
using BomgadoPrice;
using Volo.Abp.AspNetCore.TestBase;

var builder = WebApplication.CreateBuilder();

builder.Environment.ContentRootPath = GetWebProjectContentRootPathHelper.Get("BomgadoPrice.Web.csproj");
await builder.RunAbpModuleAsync<BomgadoPriceWebTestModule>(applicationName: "BomgadoPrice.Web" );

public partial class Program
{
}
