using Grpc.Core;

namespace GrpcOrderServer.Services;

public class OrderServiceImpl : OrderService.OrderServiceBase
{
    public override Task<OrderResponse> GetOrder(
        OrderRequest request,
        ServerCallContext context)
    {
        var orderDetails = new OrderResponse
        {
            OrderId = request.OrderId,
            ProductName = "Laptop Gamer",
            Price = 8500.00
        };

        return Task.FromResult(orderDetails);
    }

    public override async Task StreamOrders(
        OrderStreamRequest request,
        IServerStreamWriter<OrderResponse> responseStream,
        ServerCallContext context)
    {
        for (int i = 1; i <= request.MaxOrders; i++)
        {
            var order = new OrderResponse
            {
                OrderId = i,
                ProductName = $"Produto {i}",
                Price = 1000 + i * 10
            };

            await responseStream.WriteAsync(order);
            await Task.Delay(500);
        }
    }
}