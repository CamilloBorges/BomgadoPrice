using BomgadoPrice.Samples;
using Xunit;

namespace BomgadoPrice.EntityFrameworkCore.Applications;

[Collection(BomgadoPriceTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<BomgadoPriceEntityFrameworkCoreTestModule>
{

}
