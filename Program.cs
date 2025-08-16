using RabbitMQ.Client;

// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, RabbitMQ!");

//create rabbitMQ connection factory


//channel.ExchangeDeclare(exchange: "demo-exchange", type: RabbitMQ.Client.ExchangeType.Direct, durable: false, autoDelete: false, arguments: null);
//channel.QueueDeclare(queue: "demo-queue", durable: false, exclusive: false, autoDelete: false, arguments: null);
//channel.QueueBind(queue: "demo-queue", exchange: "demo-exchange", routingKey: "demo-routing-key-xyz");
//channel.BasicPublish(exchange: "demo-exchange", routingKey: "demo-routing-key", basicProperties: null, body: body);
var factory = new ConnectionFactory
{
    HostName = "localhost",
    Port = 8080,
    UserName = "guest",
    Password = "guest"
};

var connection = await factory.CreateConnectionAsync();
var channel = await connection.CreateChannelAsync();

// Declare a durable exchange
await channel.ExchangeDeclareAsync(
    exchange: "demo-exchange",
    type: ExchangeType.Direct,
    durable: true,
    autoDelete: false,
    arguments: null
);

// Declare a durable queue
await channel.QueueDeclareAsync(
    queue: "demo-queue",
    durable: true,
    exclusive: false,
    autoDelete: false,
    arguments: null
);

// Bind the queue to the exchange with a routing key
await channel.QueueBindAsync(queue: "demo-queue", exchange: "demo-exchange", routingKey: "demo-routing-key");

// Create a persistent message
string message = "Hello, RabbitMQ!";
var body = System.Text.Encoding.UTF8.GetBytes(message);
var properties = new RabbitMQ.Client.BasicProperties
{
    DeliveryMode = RabbitMQ.Client.DeliveryModes.Persistent
};

await channel.BasicPublishAsync(
    exchange: "demo-exchange",
    routingKey: "demo-routing-key",
    mandatory: false,
    basicProperties: properties,
    body: body
);
Console.WriteLine($" [x] Sent {message}");

//wait for user input before closing
Console.WriteLine(" Press [enter] to exit.");
Console.ReadLine();
//clean up is handled by 'using' statements
