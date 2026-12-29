namespace ShedShare.Api.Tests;

// Every API test class shares one factory and one database, and runs one at a time
[CollectionDefinition(Name)]
public class ApiCollection : ICollectionFixture<ShedShareApiFactory>
{
  public const string Name = "API";
}
