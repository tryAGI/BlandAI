#nullable enable

namespace BlandAI
{
    public partial interface ICallsClient
    {
        /// <summary>
        /// Get Call Recording<br/>
        /// Retrieve the audio recording for a completed call.
        /// </summary>
        /// <param name="callId"></param>
        /// <param name="contentType">
        /// Default Value: audio/wav
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::BlandAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> GetCallRecordingAsync(
            string callId,
            global::BlandAI.GetCallRecordingContentType? contentType = default,
            global::BlandAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Call Recording<br/>
        /// Retrieve the audio recording for a completed call.
        /// </summary>
        /// <param name="callId"></param>
        /// <param name="contentType">
        /// Default Value: audio/wav
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::BlandAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.IO.Stream> GetCallRecordingAsStreamAsync(
            string callId,
            global::BlandAI.GetCallRecordingContentType? contentType = default,
            global::BlandAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Call Recording<br/>
        /// Retrieve the audio recording for a completed call.
        /// </summary>
        /// <param name="callId"></param>
        /// <param name="contentType">
        /// Default Value: audio/wav
        /// </param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::BlandAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::BlandAI.AutoSDKHttpResponse<global::System.IO.Stream>> GetCallRecordingAsStreamAsResponseAsync(
            string callId,
            global::BlandAI.GetCallRecordingContentType? contentType = default,
            global::BlandAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Call Recording<br/>
        /// Retrieve the audio recording for a completed call.
        /// </summary>
        /// <param name="callId"></param>
        /// <param name="contentType">
        /// Default Value: audio/wav
        /// </param>
        /// <param name="destination">The buffer writer the response body is written to without materializing a byte array.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <exception cref="global::BlandAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> GetCallRecordingWriteToAsync(
            string callId,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::BlandAI.GetCallRecordingContentType? contentType = default,
            global::BlandAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Call Recording<br/>
        /// Retrieve the audio recording for a completed call.
        /// </summary>
        /// <param name="callId"></param>
        /// <param name="contentType">
        /// Default Value: audio/wav
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::BlandAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::BlandAI.AutoSDKHttpResponse<byte[]>> GetCallRecordingAsResponseAsync(
            string callId,
            global::BlandAI.GetCallRecordingContentType? contentType = default,
            global::BlandAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}