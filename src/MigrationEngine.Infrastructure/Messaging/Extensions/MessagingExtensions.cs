using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MigrationEngine.Application.Abstractions;
using MigrationEngine.Infrastructure.Messaging.Kafka;
using MigrationEngine.Infrastructure.Messaging.Kafka.Sdk;

namespace MigrationEngine.Infrastructure.Messaging.Extensions;

public static class MessagingExtensions
{
    public static IServiceCollection AddMessaging(this IServiceCollection services, IConfiguration configuration)
    {
        // Configure Kafka options
        services.Configure<KafkaOptions>(configuration.GetSection(KafkaOptions.SectionName));

        // Register Kafka producer and consumer
        services.AddSingleton<IKafkaProducer, KafkaProducerAdapter>();
        services.AddSingleton<IKafkaConsumer, KafkaConsumerAdapter>();

        // Register message bus
        services.AddScoped<IMessageBus, MessageBus>();

        return services;
    }
}
