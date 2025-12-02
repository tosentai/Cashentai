using Xunit;

namespace Tests.Common;

[CollectionDefinition("IntegrationTests", DisableParallelization = true)]
public class IntegrationTestCollection : ICollectionFixture<IntegrationTestWebFactory>
{
}