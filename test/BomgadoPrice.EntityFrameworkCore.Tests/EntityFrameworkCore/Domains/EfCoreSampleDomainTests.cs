using BomgadoPrice.Samples;
using Xunit;

namespace BomgadoPrice.EntityFrameworkCore.Domains;

[Collection(BomgadoPriceTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<BomgadoPriceEntityFrameworkCoreTestModule>
{

}
