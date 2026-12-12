
#nullable enable

namespace Descript
{
    /// <summary>
    /// Result when Agent edit failed
    /// </summary>
    public sealed partial class AgentErrorResult
    {
        /// <summary>
        /// The string `error`. A stopped agent job with this status did not complete.<br/>
        /// Read `error_message` for what went wrong.<br/>
        /// Example: error
        /// </summary>
        /// <example>error</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Descript.JsonConverters.AgentErrorResultStatusJsonConverter))]
        public global::Descript.AgentErrorResultStatus Status { get; set; }

        /// <summary>
        /// Human-readable error message<br/>
        /// Example: AI agent failed to process the request
        /// </summary>
        /// <example>AI agent failed to process the request</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ErrorMessage { get; set; }

        /// <summary>
        /// Machine-readable error code<br/>
        /// Example: agent_execution_failed
        /// </summary>
        /// <example>agent_execution_failed</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string? ErrorCode { get; set; }

        /// <summary>
        /// Model reported for this job: the canonical id for an explicit model or<br/>
        /// alias, `auto` for an `auto` request, or `inherited` when a resume keeps<br/>
        /// the conversation's model. Present on jobs submitted via the public API<br/>
        /// after the model-aliases launch; older jobs may omit it.<br/>
        /// Example: claude-opus-5.5
        /// </summary>
        /// <example>claude-opus-5.5</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("resolved_model")]
        public string? ResolvedModel { get; set; }

        /// <summary>
        /// Present only when the turn ran a different model than the conversation was on.<br/>
        /// Says why, and whether the turn uses AI credits. Show it to the user.<br/>
        /// Example: This conversation was on Underlord Explore, which is no longer available on this drive. This turn runs on the default model and uses AI credits.
        /// </summary>
        /// <example>This conversation was on Underlord Explore, which is no longer available on this drive. This turn runs on the default model and uses AI credits.</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("model_notice")]
        public string? ModelNotice { get; set; }

        /// <summary>
        /// Conversation ID for this agent session, if one was created before the error occurred.<br/>
        /// Example: a1b2c3d4-e5f6-7890-abcd-ef1234567890
        /// </summary>
        /// <example>a1b2c3d4-e5f6-7890-abcd-ef1234567890</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("conversation_id")]
        public global::System.Guid? ConversationId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentErrorResult" /> class.
        /// </summary>
        /// <param name="errorMessage">
        /// Human-readable error message<br/>
        /// Example: AI agent failed to process the request
        /// </param>
        /// <param name="status">
        /// The string `error`. A stopped agent job with this status did not complete.<br/>
        /// Read `error_message` for what went wrong.<br/>
        /// Example: error
        /// </param>
        /// <param name="errorCode">
        /// Machine-readable error code<br/>
        /// Example: agent_execution_failed
        /// </param>
        /// <param name="resolvedModel">
        /// Model reported for this job: the canonical id for an explicit model or<br/>
        /// alias, `auto` for an `auto` request, or `inherited` when a resume keeps<br/>
        /// the conversation's model. Present on jobs submitted via the public API<br/>
        /// after the model-aliases launch; older jobs may omit it.<br/>
        /// Example: claude-opus-5.5
        /// </param>
        /// <param name="modelNotice">
        /// Present only when the turn ran a different model than the conversation was on.<br/>
        /// Says why, and whether the turn uses AI credits. Show it to the user.<br/>
        /// Example: This conversation was on Underlord Explore, which is no longer available on this drive. This turn runs on the default model and uses AI credits.
        /// </param>
        /// <param name="conversationId">
        /// Conversation ID for this agent session, if one was created before the error occurred.<br/>
        /// Example: a1b2c3d4-e5f6-7890-abcd-ef1234567890
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentErrorResult(
            string errorMessage,
            global::Descript.AgentErrorResultStatus status,
            string? errorCode,
            string? resolvedModel,
            string? modelNotice,
            global::System.Guid? conversationId)
        {
            this.Status = status;
            this.ErrorMessage = errorMessage ?? throw new global::System.ArgumentNullException(nameof(errorMessage));
            this.ErrorCode = errorCode;
            this.ResolvedModel = resolvedModel;
            this.ModelNotice = modelNotice;
            this.ConversationId = conversationId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentErrorResult" /> class.
        /// </summary>
        public AgentErrorResult()
        {
        }

    }
}