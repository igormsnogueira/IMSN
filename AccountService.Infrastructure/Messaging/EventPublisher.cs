using AccountService.Application.Messaging;
using Newtonsoft.Json;
using RabbitMQ.Client;
using System;
using System.Text;
using System.Threading.Tasks;

namespace AccountService.Infrastructure.Messaging
{
    public class EventPublisher : IEventPublisher, IDisposable
    {
        private readonly IConnection _connection;
        private readonly IModel _channel;
        private const string ExchangeName = "store.events";

        public EventPublisher(string rabbitMqConnectionString)
        {
            var factory = new ConnectionFactory()
            {
                Uri = new Uri(rabbitMqConnectionString)
            };
            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();

            _channel.ExchangeDeclare(exchange: ExchangeName, type: ExchangeType.Fanout, durable: true);
        }

        public Task PublishAsync<T>(T @event) where T : class
        {
            var json = JsonConvert.SerializeObject(@event);
            var body = Encoding.UTF8.GetBytes(json);

            _channel.BasicPublish(exchange: ExchangeName,
                                  routingKey: "",
                                  basicProperties: null,
                                  body: body);

            return Task.CompletedTask;
        }

        public void Dispose()
        {
            _channel?.Close();
            _connection?.Close();
        }
    }
}
