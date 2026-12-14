#nullable enable

namespace Descript
{
    public partial interface IApiEndpointsClient
    {
        /// <summary>
        /// Import media and sequences<br/>
        /// Import media files into a new or existing project and create compositions.<br/>
        /// This endpoint can:<br/>
        /// - Create a new project if `project_id` is not provided<br/>
        /// - Import media files from URLs<br/>
        /// - Create multitrack sequences<br/>
        /// - Create compositions (timelines) from existing or new media in the project<br/>
        /// - Trigger transcription and other background processing tasks<br/>
        /// ### Media URL requirements<br/>
        /// - URLs must be accessible by Descript servers<br/>
        /// - URLs must support HTTP Range requests<br/>
        /// - Recommended to sign URLs for 12-48 hours to reduce chance of failure<br/>
        /// - [Supported file types](https://help.descript.com/add-and-manage-media/supported-file-types#importing-with-the-api): the API accepts more containers and codecs than the app, including MXF, MPEG-TS, and AVI<br/>
        /// ### Direct file upload<br/>
        /// Instead of providing a URL, you can upload files directly by specifying `content_type` and `file_size` for a media item. The response will include a signed `upload_url` for each direct upload item. PUT the file bytes to that URL, and the import job will process it automatically. See the [Direct file upload](#tag/Direct-file-upload) guide for a full walkthrough.<br/>
        /// When text uploads are enabled for the drive, supported text files go to Project Files. Use direct upload and leave their IDs out of composition clips and sequence tracks. A request that uses an uploaded text file as a clip or track returns `400`.<br/>
        /// ### Async Operations<br/>
        /// Imports run in the background and return a `job_id`. Monitor progress via the [GET /jobs/{job_id}](#operation/getJob) endpoint.<br/>
        /// ### Dynamic webhook<br/>
        /// If `callback_url` is provided, Descript will POST the job status to that URL when the job finishes (successfully or not).<br/>
        /// The payload will match the format returned by [GET /jobs/{job_id}](#operation/getJob).
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Descript.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Descript.ImportProjectMediaResponse> ImportProjectMediaAsync(

            global::Descript.ImportProjectMediaRequest request,
            global::Descript.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Import media and sequences<br/>
        /// Import media files into a new or existing project and create compositions.<br/>
        /// This endpoint can:<br/>
        /// - Create a new project if `project_id` is not provided<br/>
        /// - Import media files from URLs<br/>
        /// - Create multitrack sequences<br/>
        /// - Create compositions (timelines) from existing or new media in the project<br/>
        /// - Trigger transcription and other background processing tasks<br/>
        /// ### Media URL requirements<br/>
        /// - URLs must be accessible by Descript servers<br/>
        /// - URLs must support HTTP Range requests<br/>
        /// - Recommended to sign URLs for 12-48 hours to reduce chance of failure<br/>
        /// - [Supported file types](https://help.descript.com/add-and-manage-media/supported-file-types#importing-with-the-api): the API accepts more containers and codecs than the app, including MXF, MPEG-TS, and AVI<br/>
        /// ### Direct file upload<br/>
        /// Instead of providing a URL, you can upload files directly by specifying `content_type` and `file_size` for a media item. The response will include a signed `upload_url` for each direct upload item. PUT the file bytes to that URL, and the import job will process it automatically. See the [Direct file upload](#tag/Direct-file-upload) guide for a full walkthrough.<br/>
        /// When text uploads are enabled for the drive, supported text files go to Project Files. Use direct upload and leave their IDs out of composition clips and sequence tracks. A request that uses an uploaded text file as a clip or track returns `400`.<br/>
        /// ### Async Operations<br/>
        /// Imports run in the background and return a `job_id`. Monitor progress via the [GET /jobs/{job_id}](#operation/getJob) endpoint.<br/>
        /// ### Dynamic webhook<br/>
        /// If `callback_url` is provided, Descript will POST the job status to that URL when the job finishes (successfully or not).<br/>
        /// The payload will match the format returned by [GET /jobs/{job_id}](#operation/getJob).
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Descript.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Descript.AutoSDKHttpResponse<global::Descript.ImportProjectMediaResponse>> ImportProjectMediaAsResponseAsync(

            global::Descript.ImportProjectMediaRequest request,
            global::Descript.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Import media and sequences<br/>
        /// Import media files into a new or existing project and create compositions.<br/>
        /// This endpoint can:<br/>
        /// - Create a new project if `project_id` is not provided<br/>
        /// - Import media files from URLs<br/>
        /// - Create multitrack sequences<br/>
        /// - Create compositions (timelines) from existing or new media in the project<br/>
        /// - Trigger transcription and other background processing tasks<br/>
        /// ### Media URL requirements<br/>
        /// - URLs must be accessible by Descript servers<br/>
        /// - URLs must support HTTP Range requests<br/>
        /// - Recommended to sign URLs for 12-48 hours to reduce chance of failure<br/>
        /// - [Supported file types](https://help.descript.com/add-and-manage-media/supported-file-types#importing-with-the-api): the API accepts more containers and codecs than the app, including MXF, MPEG-TS, and AVI<br/>
        /// ### Direct file upload<br/>
        /// Instead of providing a URL, you can upload files directly by specifying `content_type` and `file_size` for a media item. The response will include a signed `upload_url` for each direct upload item. PUT the file bytes to that URL, and the import job will process it automatically. See the [Direct file upload](#tag/Direct-file-upload) guide for a full walkthrough.<br/>
        /// When text uploads are enabled for the drive, supported text files go to Project Files. Use direct upload and leave their IDs out of composition clips and sequence tracks. A request that uses an uploaded text file as a clip or track returns `400`.<br/>
        /// ### Async Operations<br/>
        /// Imports run in the background and return a `job_id`. Monitor progress via the [GET /jobs/{job_id}](#operation/getJob) endpoint.<br/>
        /// ### Dynamic webhook<br/>
        /// If `callback_url` is provided, Descript will POST the job status to that URL when the job finishes (successfully or not).<br/>
        /// The payload will match the format returned by [GET /jobs/{job_id}](#operation/getJob).
        /// </summary>
        /// <param name="projectId">
        /// Existing project ID to import media into. If not provided, a new project will be created.<br/>
        /// When importing into an existing project, media filenames must not conflict with existing files.<br/>
        /// Example: 9f36ee32-5a2c-47e7-b1a3-94991d3e3ddb
        /// </param>
        /// <param name="projectName">
        /// Name for the new project. Only used when project_id is not provided.<br/>
        /// Example: Marketing Video
        /// </param>
        /// <param name="teamAccess">
        /// Access level for drive members. Only applicable when creating a new project<br/>
        /// (when project_id is not provided). Defaults to `none` if not specified.<br/>
        /// - edit: Users can edit the project<br/>
        /// - comment: Users can view and comment but not edit<br/>
        /// - view: Users can view but not comment or edit<br/>
        /// - none: No shared access (private to owner)<br/>
        /// Default Value: none<br/>
        /// Example: edit
        /// </param>
        /// <param name="folderName">
        /// Folder path to place the new project in (e.g. "Clients/Acme/Videos").<br/>
        /// Supports nested paths using "/" as separator. Only applicable when creating a new project<br/>
        /// (when project_id is not provided). Existing folders along the path are reused; missing<br/>
        /// segments are created automatically.<br/>
        /// Example: Clients/Acme
        /// </param>
        /// <param name="workspaceName">
        /// Existing workspace to create the new project in, matched by name (case-insensitive).<br/>
        /// Only applicable when creating a new project (when project_id is not provided).<br/>
        /// Reserved names: `Personal` (your private space) and `General` (the shared drive workspace).<br/>
        /// Any other value is looked up as a custom workspace name; unknown names return 404.<br/>
        /// When omitted, `team_access` is passed through unchanged.<br/>
        /// When set to `Personal`, `team_access` must be `none` or omitted.<br/>
        /// When set to `General` or a custom workspace name, `team_access` must be<br/>
        /// `edit`, `comment`, or `view`; omitting it defaults to `view`, and `none` is rejected.<br/>
        /// For custom workspaces, the caller must be a member of that workspace.<br/>
        /// Example: Marketing
        /// </param>
        /// <param name="addMedia">
        /// Map of media reference IDs (display names with optional folder paths) to media import items.<br/>
        /// Keys are the display names that will appear in the project (e.g., "Misc/intro.mp4" or "demo.mp4").<br/>
        /// Values define how to import each media item (URL import or multitrack sequence).<br/>
        /// Example: {"Misc/intro.mp4":{"url":"https://example.com/intro.mp4"},"demo.mp4":{"url":"https://example.com/demo.mp4"},"Multicam_Track":{"tracks":[{"media":"Recordings/camera1.mp4","offset":0},{"media":"Recordings/camera2.mp4","offset":50}]}}
        /// </param>
        /// <param name="addCompositions">
        /// Optional list of compositions to create in the project
        /// </param>
        /// <param name="callbackUrl">
        /// Optional webhook URL to call when the job completes or fails.<br/>
        /// Descript will POST the job status (same format as [GET /jobs/{job_id}](#operation/getJob)) to this URL.<br/>
        /// Example: https://example.com/webhooks/descript/job_callback
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Descript.ImportProjectMediaResponse> ImportProjectMediaAsync(
            global::System.Guid? projectId = default,
            string? projectName = default,
            global::Descript.ImportProjectMediaRequestTeamAccess? teamAccess = default,
            string? folderName = default,
            string? workspaceName = default,
            global::System.Collections.Generic.Dictionary<string, global::Descript.OneOf<global::Descript.ImportProjectMediaRequestAddMediaUrlImport, global::Descript.ImportProjectMediaRequestAddMediaDirectUpload, global::Descript.ImportProjectMediaRequestAddMediaMultitrackSequence>>? addMedia = default,
            global::System.Collections.Generic.IList<global::Descript.ImportProjectMediaRequestAddComposition>? addCompositions = default,
            string? callbackUrl = default,
            global::Descript.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}