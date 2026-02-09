using Confluent.Kafka;

namespace Ecommerce.OrderService.Kafka
{
  public  interface IKafkaProducer
    {
        Task ProduceAsync(string Topic,Message<string,string> message);
    }
    public class KafkaProducer : IKafkaProducer
    {

        private readonly IProducer<string,string> _producer;
        public KafkaProducer() 
        {
            var config = new ConsumerConfig
            {
                GroupId = "order-group",
                BootstrapServers="localhost:9092",
                AutoOffsetReset = AutoOffsetReset.Earliest
            };
            this._producer = new ProducerBuilder<string, string>(config).Build();
        }

        public Task   ProduceAsync(string Topic, Message<string, string> message)
           
        {

            return this._producer.ProduceAsync(Topic, message);
        }
    }
}
