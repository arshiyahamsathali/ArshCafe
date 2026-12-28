namespace RestaurantManagement.Api.Services;

public class GreetingService : IGreetingService
{
    private readonly Guid _instanceId = Guid.NewGuid();

    public string Greet(string restaurantName)
        => $"Welcome to {restaurantName}! (service instance {_instanceId})";
}
