using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace RABBITMQMASSTRANSITDEMO.CONSUMER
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

            Console.WriteLine("waiting for messages......");

            // create consumer

            var consumer = new AsyncEventingBasicConsumer(channel);
            consumer.ReceivedAsync += async (sender, eventArgs) =>
            {
                var body = eventArgs.Body.ToArray();
                string message = Encoding.UTF8.GetString(body);

                Console.WriteLine($"Received {message}");

                await ((AsyncEventingBasicConsumer)sender).Channel.BasicAckAsync(
                    eventArgs.DeliveryTag,
                    multiple: false
                );
            };
            await channel.BasicConsumeAsync(queue: "message", autoAck: false, consumer: consumer);

            Console.ReadLine();
        }
    }
}
