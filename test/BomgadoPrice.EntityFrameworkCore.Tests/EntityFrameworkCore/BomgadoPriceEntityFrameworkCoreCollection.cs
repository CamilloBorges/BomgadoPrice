using Xunit;

namespace BomgadoPrice.EntityFrameworkCore;

[CollectionDefinition(BomgadoPriceTestConsts.CollectionDefinitionName)]
public class BomgadoPriceEntityFrameworkCoreCollection : ICollectionFixture<BomgadoPriceEntityFrameworkCoreFixture>
{

}
