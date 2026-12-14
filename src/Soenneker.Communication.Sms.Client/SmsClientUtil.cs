using Azure.Communication.Sms;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Soenneker.Communication.Sms.Client.Abstract;
using Soenneker.Extensions.Configuration;
using Soenneker.Utils.AsyncSingleton;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.Communication.Sms.Client;

/// <inheritdoc cref="ISmsClientUtil"/>
public sealed class SmsClientUtil: ISmsClientUtil
{
    private readonly AsyncSingleton<SmsClient> _client;
    private readonly ILogger<SmsClientUtil> _logger;
    private readonly IConfiguration _configuration;

    public SmsClientUtil(ILogger<SmsClientUtil> logger, IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
        _client = new AsyncSingleton<SmsClient>(this,
            static (state, _) => new ValueTask<SmsClient>(((SmsClientUtil)state).CreateClient()));
    }

    private SmsClient CreateClient()
    {
        _logger.LogInformation("Connecting Azure Communication SMS Client...");

        var connectionString = _configuration.GetStringStrict("Azure:CommunicationServices:ConnectionString");

        return new SmsClient(connectionString);
    }

    public ValueTask<SmsClient> Get(CancellationToken cancellationToken = default)
    {
        return _client.Get(cancellationToken);
    }

    /// <summary>
    /// Releases resources used by the current instance.
    /// </summary>
    public void Dispose()
    {
        _client.Dispose();
    }

    /// <summary>
    /// Asynchronously releases resources used by the current instance.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public ValueTask DisposeAsync()
    {
        return _client.DisposeAsync();
    }
}
