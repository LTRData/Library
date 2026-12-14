#if NET461_OR_GREATER || NETSTANDARD || NETCOREAPP

using System;
using System.Collections.Specialized;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace LTRData.Extensions;

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

public static class WebExtensions
{
#if NETFRAMEWORK

    public static string Get(this NameValueCollection dict, string key) => dict[key];

    public static void AppendHeader(this System.Web.HttpResponse response, string key, string value) => response.Headers.Add(key, value);

    public static void AppendHeader(this System.Web.HttpResponse response, string key, DateTime value) => response.Headers.Add(key, value.ToUniversalTime().ToString("R"));
#else
    /// <summary>Retains the .NET Framework entry point for callers that read a value by name.</summary>
    public static string? Get(this NameValueCollection dict, string key) => dict[key];
#endif

#if NET5_0_OR_GREATER
    // Preserve the entry points referenced by clients compiled for .NET Standard.
    public static Task<Stream> GetStreamAsync(this HttpClient httpClient, string uri, CancellationToken cancellationToken)
        => httpClient.GetStreamAsync(uri, cancellationToken);

    public static Task<Stream> GetStreamAsync(this HttpClient httpClient, Uri uri, CancellationToken cancellationToken)
        => httpClient.GetStreamAsync(uri, cancellationToken);

    public static Task<byte[]> ReadAsByteArrayAsync(this HttpContent httpClient, CancellationToken cancellationToken)
        => httpClient.ReadAsByteArrayAsync(cancellationToken);

    public static Task<Stream> ReadAsStreamAsync(this HttpContent httpClient, CancellationToken cancellationToken)
        => httpClient.ReadAsStreamAsync(cancellationToken);

    public static Task<string> ReadAsStringAsync(this HttpContent httpClient, CancellationToken cancellationToken)
        => httpClient.ReadAsStringAsync(cancellationToken);
#else
    public static Task<Stream> GetStreamAsync(this HttpClient httpClient, string uri, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return httpClient.GetStreamAsync(uri);
    }

    public static Task<Stream> GetStreamAsync(this HttpClient httpClient, Uri uri, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return httpClient.GetStreamAsync(uri);
    }

    public static Task<byte[]> ReadAsByteArrayAsync(this HttpContent httpClient, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return httpClient.ReadAsByteArrayAsync();
    }

    public static Task<Stream> ReadAsStreamAsync(this HttpContent httpClient, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return httpClient.ReadAsStreamAsync();
    }

    public static Task<string> ReadAsStringAsync(this HttpContent httpClient, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return httpClient.ReadAsStringAsync();
    }
#endif
}

#endif
