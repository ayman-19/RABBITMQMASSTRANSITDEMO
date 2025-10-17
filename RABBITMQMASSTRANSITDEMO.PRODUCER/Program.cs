using System.Text;
using RabbitMQ.Client;

namespace RABBITMQMASSTRANSITDEMO.PRODUCER
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            // create factory
            var factory = new ConnectionFactory() { HostName = "localhost" };

            // create connection and channel
            using var connection = await factory.CreateConnectionAsync();
            using var channel = await connection.CreateChannelAsync();

            // declare queue

            await channel.QueueDeclareAsync(
                queue: "message",
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null
            );

            for (int i = 0; i < 10; i++)
            {
                string message = $"{DateTime.UtcNow} - {Guid.NewGuid()}";

                var body = Encoding.UTF8.GetBytes(message);

                await channel.BasicPublishAsync(
                    exchange: string.Empty,
                    routingKey: "message",
                    mandatory: true,
                    basicProperties: new BasicProperties { Persistent = true },
                    body: body
                );

                Console.WriteLine($" Sent {message}");

                await Task.Delay(3000);
            }

            Console.ReadLine();
        }
    }
}
