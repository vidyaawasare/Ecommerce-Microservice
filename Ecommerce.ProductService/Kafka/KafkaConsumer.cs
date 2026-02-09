using Confluent.Kafka;
using Ecommerce.Model;
using Ecommerce.ProductService.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;

namespace Ecommerce.ProductService.Kafka
{
    public interface IKafkaConsumer
    {
        Task ConsumeAsync(string Topic, CancellationToken cancellationToken);
    }

    public class KafkaConsumer(IServiceScopeFactory scopeFactory) : BackgroundService
    {
        //public KafkaConsumer(): this(default!) { }
      

        private readonly IServiceScopeFactory _scopeFactory = scopeFactory;

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            return Task.Run(() =>
            {
                _ = ConsumeAsync("order-topic", stoppingToken);
            }, stoppingToken);
        }




        private readonly ProductDBContext _dbcontext;
        //public KafkaConsumer(IConsumer<string, string> consumer, ProductDBContext dbcontext)
        //{

        //}
        public async Task ConsumeAsync (string Topic, CancellationToken cancellationToken)
                {

            //   private readonly IConsumer<string, string> _consumer;
            var config = new ConsumerConfig
            {
                GroupId = "order-group",
                BootstrapServers = "localhost:9092",
                AutoOffsetReset = AutoOffsetReset.Earliest
            };
            using var consumer = new ConsumerBuilder<string, string>(config).Build();
            consumer.Subscribe(Topic);
            while (!cancellationToken.IsCancellationRequested)
            {
                var consumeResult = consumer.Consume(cancellationToken);

                var order = JsonConvert.DeserializeObject<OrderModel>(consumeResult.Message.Value);
                using var scope = _scopeFactory.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<ProductDBContext>();

                var product = await dbContext.Products.FindAsync(order.ProductId);
                if (product != null)
                {
                    product.quantity -= order.Quantity;
                    await dbContext.SaveChangesAsync();
                }
            }
            consumer.Close();
        }
    } }
