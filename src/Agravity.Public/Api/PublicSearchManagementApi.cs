/*
 * Agravity OpenAPI Documentation - Public Functions
 *
 * <p>The Agravity Public API provides comprehensive access to digital asset management functionality for technical integrations, portals, and third-party applications. These endpoints are designed for programmatic access with API key authentication.</p><br/><h2>Access &amp; Security</h2><br/><b>API key is required to access these endpoints.</b><br/><ul><li>API Key Authentication - Each request requires a valid API key in headers or parameters</li><li>Portal-Aware - Many endpoints support portal context for multi-tenant scenarios</li><li>Service-to-Service Communication - Designed for backend-to-backend integrations</li><li>Stable &amp; Versioned - Public API versioning ensures backward compatibility</li></ul><h2>Core Features &amp; Operations</h2><ul><li><strong>Asset Management</strong> - Create, retrieve, update assets with full metadata support; manage versions and publish assets</li><li><strong>Collection Management</strong> - Create and organize collections hierarchically; retrieve collection type definitions and structures</li><li><strong>Asset Operations</strong> - Retrieve asset blobs (thumbnails, optimized, original); rotate and resize images; find similar assets using AI reverse search</li><li><strong>Image Editing</strong> - Apply transformations to images with advanced parameters (resize, crop, filter, color space, DPI, quality, depth)</li><li><strong>Asset Publishing</strong> - Publish assets to various targets (Vimeo, CDN); manage published asset information</li><li><strong>Asset Versioning</strong> - Create, restore, and manage asset versions; track version history with descriptions</li><li><strong>Asset Relations</strong> - Create and manage relationships between assets with hierarchical or standard relations; organize assets into logical groups</li><li><strong>Asset Relation Types</strong> - Retrieve relation type definitions including hierarchical, sequential, and unique-per-asset configurations</li><li><strong>Full-Text Search</strong> - Search assets and collections with advanced filtering, facets, and sorting capabilities</li><li><strong>Collection Sharing</strong> - Create shared collections with expiration dates, password protection, and download limits</li><li><strong>Quick Shares</strong> - Create quick share links for rapid asset sharing with expiration management</li><li><strong>Portals</strong> - Full portal management with authentication, custom theming, and asset filtering</li><li><strong>Secure Upload</strong> - Secure file upload endpoints with validation and SAS token generation</li><li><strong>Download Management</strong> - Create ZIP packages of assets with format specifications; track download progress</li><li><strong>Download Formats</strong> - Define and apply custom image transformations and optimizations for downloads</li><li><strong>Authentication</strong> - Generate SAS tokens for container write access; retrieve user information</li><li><strong>Configuration</strong> - Access frontend configuration values and system settings</li><li><strong>Helper Tools</strong> - Get searchable items, filterable items, user-defined lists, and static defined lists</li><li><strong>Translations</strong> - Retrieve translations for all entities in multiple languages</li><li><strong>Deleted Entities Tracking</strong> - Track deleted assets, collections, and other entities by date</li></ul><h2>Available Endpoints by Category</h2><ul><li><strong>Asset Management</strong> - /assets, /assets/{id}, /assetsupload</li><li><strong>Asset Relations</strong> - /assetrelations, /assetrelations/{id} (create, read, update, delete asset relationships)</li><li><strong>Asset Relation Types</strong> - /assetrelationtypes, /assetrelationtypes/{id} (retrieve relation type definitions and configurations)</li><li><strong>Asset Operations</strong> - /assets/{id}/blobs, /assets/{id}/collections, /assets/{id}/tocollection, /assets/{id}/download, /assets/{id}/resize, /assets/{id}/imageedit, /assets/{id}/availability</li><li><strong>Asset Publishing</strong> - /assets/{id}/publish, /assets/{id}/publish/{pid}</li><li><strong>Asset Versioning</strong> - /assets/{id}/versions, /assets/{id}/versionsupload, /assets/{id}/versions/{vNr}/restore</li><li><strong>AI Operations</strong> - /ai/reverseassetsearch (find similar assets using image)</li><li><strong>Collection Management</strong> - /collections, /collections/{id}, /collections/{id}/ancestors, /collections/{id}/descendants, /collections/{id}/previews, /collectionsbynames</li><li><strong>Collection Types</strong> - /collectiontypes, /collectiontypes/{id}, /collectiontypesitems</li><li><strong>Search</strong> - /search, /search/facet, /searchadmin/status</li><li><strong>Saved Searches</strong> - /savedsearches</li><li><strong>Collection Sharing</strong> - /shared/{id}, /shared/{id}/zip, /quickshares/{id}</li><li><strong>Secure Upload</strong> - /secureupload/{id}, /secureupload/{id}/upload</li><li><strong>Portal Management</strong> - /portals/{id}, /portals/{id}/config, /portals/{id}/zip, /portals/{id}/assetids, /portalsenhancetoken, /portalssaveuserattributes</li><li><strong>Authentication</strong> - /auth/containerwrite/{containerName}, /auth/inbox, /auth/users/{id}</li><li><strong>Download Formats</strong> - /downloadformats, /downloadformats-shared</li><li><strong>Configuration</strong> - /config/frontend</li><li><strong>Static Defined Lists</strong> - /staticdefinedlists, /staticdefinedlists/{id}</li><li><strong>User-Defined Lists</strong> - /helper/userdefinedlists</li><li><strong>Helper Tools</strong> - /helper/searchableitemnames, /helper/searchableitems, /helper/filterableitems</li><li><strong>Translations</strong> - /translations/{id}, /translations/{id}/{property}, /translations/{id}/custom/{customField}</li><li><strong>Web App Data</strong> - /webappdata/{id}, /data/collectiontype/{id}</li><li><strong>Workspace Management</strong> - /workspaces, /workspaces/{id}</li><li><strong>General</strong> - /version, /deleted, /durable/{instanceId}, /public/view, /signalr/negotiate</li></ul><h2>Typical Use Cases</h2><ul><li>E-commerce platforms - Product image management and dynamic optimization</li><li>Marketing automation - Asset distribution across channels with version control</li><li>Portal systems - Multi-tenant asset galleries with custom theming and permissions</li><li>Headless CMS integration - Content delivery with dynamic transformations</li><li>Mobile applications - Asset retrieval with mobile-optimized formats</li><li>AI-powered workflows - Reverse image search and automatic metadata generation</li><li>Asset sharing platforms - Secure sharing with expiration and password protection</li><li>Digital distribution - ZIP creation and bulk download management</li><li>Multi-language content - Translation management across all assets and collections</li><li>Real-time monitoring - Deletion tracking and version history auditing</li></ul><h2>Key Capabilities</h2><ul><li>Full CRUD operations on assets, collections, and related entities</li><li>Asset relationship management with hierarchical and standard relations</li><li>Advanced image transformation with ImageMagick integration</li><li>AI-powered reverse image search for asset discovery</li><li>Multi-language support with translation dictionaries</li><li>Granular permission control and role-based access</li><li>Portal creation with custom authentication and theming</li><li>Hierarchical collection organization with dynamic filtering</li><li>Real-time search with faceted navigation and advanced filtering</li><li>Secure sharing with expiration and password protection</li><li>Blob storage integration with SAS token generation</li><li>Comprehensive asset versioning and restoration</li><li>SignalR support for real-time notifications</li></ul><h2>Authentication &amp; Authorization</h2><p>All endpoints (except public share endpoints) require API key authentication. The API key can be provided:</p><ul><li>As query parameter: ?code=YOUR_API_KEY</li><li>As header: x-functions-key: YOUR_API_KEY</li></ul><p>Portal endpoints may have additional authentication methods (OAuth, Azure AD, Auth0, password) depending on portal configuration.</p><h2>Support</h2><p>For technical support or integration questions, contact <a href=\"mailto:support@agravity.io\">support@agravity.io</a> or visit <a href=\"https://agravity.io\">https://agravity.io</a>.</p><br/><p>Copyright © Agravity GmbH 2026. All Rights Reserved</p>
 *
 * The version of the OpenAPI document: 11.0.4
 * Contact: support@agravity.io
 * Generated by: https://github.com/openapitools/openapi-generator.git
 */


using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net;
using System.Net.Mime;
using Agravity.Public.Client;
using Agravity.Public.Model;

namespace Agravity.Public.Api
{

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IPublicSearchManagementApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// 
        /// </summary>
        /// <remarks>
        /// This endpoint returns one facet based on the search parameters.
        /// </remarks>
        /// <exception cref="Agravity.Public.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="name">The name of the facet.</param>
        /// <param name="s">The search string which should be found.</param>
        /// <param name="collectiontypeid">Limits the result on all collections from the given collectiontypeid parameter. (optional)</param>
        /// <param name="collectionid">Limits the result on collection id (and siblings). Will be overwritten by collectiontypeid parameter. (optional)</param>
        /// <param name="workspaceid">Limits the result on all collection types of the given workspace. Overwritten by collectiontypeid or collectionid parameter. (optional)</param>
        /// <param name="mode">Two modes supported: \&quot;any\&quot; or \&quot;all\&quot; search terms should be applied. (Only if Azure Search is enabled) (optional)</param>
        /// <param name="filter">Key value filter for filterable strings and string collections separated by special &#39;,,,&#39;. For date or numbers \&quot;&lt;\&quot;, \&quot;&#x3D;\&quot; and \&quot;&gt;\&quot; are possible. Mode influences AND (all) and OR (any) of all filters. Multiple filters are separated by semicolons. (Only if Azure Search is enabled) (optional)</param>
        /// <param name="scopefilter">Colon separated key value filter for additional scopes. It applies the same conventions as for filter parameter. (optional)</param>
        /// <param name="ids">Comma separated values list with all ids which should be returned. (optional)</param>
        /// <param name="portalId">If the search should be redirected to a specific portal. (optional)</param>
        /// <param name="operationIndex">Index associated with the operation.</param>
        /// <returns>SearchFacet</returns>
        SearchFacet HttpGetSearchFacetByName(string name, string s, string collectiontypeid = default, string collectionid = default, string workspaceid = default, string mode = default, string filter = default, string scopefilter = default, string ids = default, string portalId = default, int operationIndex = 0);

        /// <summary>
        /// 
        /// </summary>
        /// <remarks>
        /// This endpoint returns one facet based on the search parameters.
        /// </remarks>
        /// <exception cref="Agravity.Public.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="name">The name of the facet.</param>
        /// <param name="s">The search string which should be found.</param>
        /// <param name="collectiontypeid">Limits the result on all collections from the given collectiontypeid parameter. (optional)</param>
        /// <param name="collectionid">Limits the result on collection id (and siblings). Will be overwritten by collectiontypeid parameter. (optional)</param>
        /// <param name="workspaceid">Limits the result on all collection types of the given workspace. Overwritten by collectiontypeid or collectionid parameter. (optional)</param>
        /// <param name="mode">Two modes supported: \&quot;any\&quot; or \&quot;all\&quot; search terms should be applied. (Only if Azure Search is enabled) (optional)</param>
        /// <param name="filter">Key value filter for filterable strings and string collections separated by special &#39;,,,&#39;. For date or numbers \&quot;&lt;\&quot;, \&quot;&#x3D;\&quot; and \&quot;&gt;\&quot; are possible. Mode influences AND (all) and OR (any) of all filters. Multiple filters are separated by semicolons. (Only if Azure Search is enabled) (optional)</param>
        /// <param name="scopefilter">Colon separated key value filter for additional scopes. It applies the same conventions as for filter parameter. (optional)</param>
        /// <param name="ids">Comma separated values list with all ids which should be returned. (optional)</param>
        /// <param name="portalId">If the search should be redirected to a specific portal. (optional)</param>
        /// <param name="operationIndex">Index associated with the operation.</param>
        /// <returns>ApiResponse of SearchFacet</returns>
        ApiResponse<SearchFacet> HttpGetSearchFacetByNameWithHttpInfo(string name, string s, string collectiontypeid = default, string collectionid = default, string workspaceid = default, string mode = default, string filter = default, string scopefilter = default, string ids = default, string portalId = default, int operationIndex = 0);
        /// <summary>
        /// 
        /// </summary>
        /// <remarks>
        /// This endpoint returns a configured max amount of results for search terms using query parameters.
        /// </remarks>
        /// <exception cref="Agravity.Public.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="s">The search string which should be found.</param>
        /// <param name="limit">How many results should be returend. 0 is backend configuration limit. (optional)</param>
        /// <param name="skip">(default: 0) - Used for paging - how many items should be skipped before next limit results will be fetched. (optional)</param>
        /// <param name="collectiontypeid">Limits the result on all collections from the given collectiontypeid parameter. (optional)</param>
        /// <param name="collectionid">Limits the result on collection id (and siblings). Will be overwritten by collectiontypeid parameter. (optional)</param>
        /// <param name="workspaceid">Limits the result on all collection types of the given workspace. Overwritten by collectiontypeid or collectionid parameter. (optional)</param>
        /// <param name="mode">Two modes supported: \&quot;any\&quot; or \&quot;all\&quot; search terms should be applied. (Only if Azure Search is enabled) (optional)</param>
        /// <param name="expose">This will expose the thumbnail asset blob incl. URL with SAS Token. (optional)</param>
        /// <param name="filter">Colon separated key value filter for filterable strings and string collections. For date or numbers \&quot;&lt;\&quot;, \&quot;&#x3D;\&quot; and \&quot;&gt;\&quot; are possible. Mode influences AND (all) and OR (any) of all filters. Multiple filters are separated by semicolons. (Only if Azure Search is enabled) (optional)</param>
        /// <param name="broadness">Search Broadness: Can be 0, 1 or 2. (0 is the most exact search, 2 is the broadest search) (1, 2 is with AI) (optional)</param>
        /// <param name="relId">The ID of the relation which this search is limited to. (Only the assets in this relation are returend) (optional)</param>
        /// <param name="scopefilter">Colon separated key value filter for additional scopes. It applies the same conventions as for filter parameter. (optional)</param>
        /// <param name="orderby">Sortable fields can be used. For descendant sorting use leading \&quot;!\&quot;. (Only if Azure Search is enabled) (optional)</param>
        /// <param name="ids">Comma separated values list with all ids which should be returned. (optional)</param>
        /// <param name="portalId">If the search should be redirected to a specific portal. (optional)</param>
        /// <param name="translations">When default language should be returned and the translation dictionary is delivered. (Ignores the \&quot;Accept-Language\&quot; header) (optional)</param>
        /// <param name="acceptLanguage">The requested language of the response. If not matching it falls back to default language. (optional)</param>
        /// <param name="operationIndex">Index associated with the operation.</param>
        /// <returns>SearchResult</returns>
        SearchResult HttpGlobalSearch(string s, int? limit = default, int? skip = default, string collectiontypeid = default, string collectionid = default, string workspaceid = default, string mode = default, bool? expose = default, string filter = default, int? broadness = default, string relId = default, string scopefilter = default, string orderby = default, string ids = default, string portalId = default, bool? translations = default, string acceptLanguage = default, int operationIndex = 0);

        /// <summary>
        /// 
        /// </summary>
        /// <remarks>
        /// This endpoint returns a configured max amount of results for search terms using query parameters.
        /// </remarks>
        /// <exception cref="Agravity.Public.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="s">The search string which should be found.</param>
        /// <param name="limit">How many results should be returend. 0 is backend configuration limit. (optional)</param>
        /// <param name="skip">(default: 0) - Used for paging - how many items should be skipped before next limit results will be fetched. (optional)</param>
        /// <param name="collectiontypeid">Limits the result on all collections from the given collectiontypeid parameter. (optional)</param>
        /// <param name="collectionid">Limits the result on collection id (and siblings). Will be overwritten by collectiontypeid parameter. (optional)</param>
        /// <param name="workspaceid">Limits the result on all collection types of the given workspace. Overwritten by collectiontypeid or collectionid parameter. (optional)</param>
        /// <param name="mode">Two modes supported: \&quot;any\&quot; or \&quot;all\&quot; search terms should be applied. (Only if Azure Search is enabled) (optional)</param>
        /// <param name="expose">This will expose the thumbnail asset blob incl. URL with SAS Token. (optional)</param>
        /// <param name="filter">Colon separated key value filter for filterable strings and string collections. For date or numbers \&quot;&lt;\&quot;, \&quot;&#x3D;\&quot; and \&quot;&gt;\&quot; are possible. Mode influences AND (all) and OR (any) of all filters. Multiple filters are separated by semicolons. (Only if Azure Search is enabled) (optional)</param>
        /// <param name="broadness">Search Broadness: Can be 0, 1 or 2. (0 is the most exact search, 2 is the broadest search) (1, 2 is with AI) (optional)</param>
        /// <param name="relId">The ID of the relation which this search is limited to. (Only the assets in this relation are returend) (optional)</param>
        /// <param name="scopefilter">Colon separated key value filter for additional scopes. It applies the same conventions as for filter parameter. (optional)</param>
        /// <param name="orderby">Sortable fields can be used. For descendant sorting use leading \&quot;!\&quot;. (Only if Azure Search is enabled) (optional)</param>
        /// <param name="ids">Comma separated values list with all ids which should be returned. (optional)</param>
        /// <param name="portalId">If the search should be redirected to a specific portal. (optional)</param>
        /// <param name="translations">When default language should be returned and the translation dictionary is delivered. (Ignores the \&quot;Accept-Language\&quot; header) (optional)</param>
        /// <param name="acceptLanguage">The requested language of the response. If not matching it falls back to default language. (optional)</param>
        /// <param name="operationIndex">Index associated with the operation.</param>
        /// <returns>ApiResponse of SearchResult</returns>
        ApiResponse<SearchResult> HttpGlobalSearchWithHttpInfo(string s, int? limit = default, int? skip = default, string collectiontypeid = default, string collectionid = default, string workspaceid = default, string mode = default, bool? expose = default, string filter = default, int? broadness = default, string relId = default, string scopefilter = default, string orderby = default, string ids = default, string portalId = default, bool? translations = default, string acceptLanguage = default, int operationIndex = 0);
        /// <summary>
        /// 
        /// </summary>
        /// <remarks>
        /// This endpoint returns a configured max amount of results for search options in the request body.
        /// </remarks>
        /// <exception cref="Agravity.Public.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="azSearchOptions">Search options for the request body.</param>
        /// <param name="translations">When default language should be returned and the translation dictionary is delivered. (Ignores the \&quot;Accept-Language\&quot; header) (optional)</param>
        /// <param name="acceptLanguage">The requested language of the response. If not matching it falls back to default language. (optional)</param>
        /// <param name="expose">This will expose the thumbnail asset blob incl. URL with SAS Token. (optional)</param>
        /// <param name="operationIndex">Index associated with the operation.</param>
        /// <returns>SearchResult</returns>
        SearchResult HttpGlobalSearchPost(AzSearchOptions azSearchOptions, bool? translations = default, string acceptLanguage = default, bool? expose = default, int operationIndex = 0);

        /// <summary>
        /// 
        /// </summary>
        /// <remarks>
        /// This endpoint returns a configured max amount of results for search options in the request body.
        /// </remarks>
        /// <exception cref="Agravity.Public.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="azSearchOptions">Search options for the request body.</param>
        /// <param name="translations">When default language should be returned and the translation dictionary is delivered. (Ignores the \&quot;Accept-Language\&quot; header) (optional)</param>
        /// <param name="acceptLanguage">The requested language of the response. If not matching it falls back to default language. (optional)</param>
        /// <param name="expose">This will expose the thumbnail asset blob incl. URL with SAS Token. (optional)</param>
        /// <param name="operationIndex">Index associated with the operation.</param>
        /// <returns>ApiResponse of SearchResult</returns>
        ApiResponse<SearchResult> HttpGlobalSearchPostWithHttpInfo(AzSearchOptions azSearchOptions, bool? translations = default, string acceptLanguage = default, bool? expose = default, int operationIndex = 0);
        /// <summary>
        /// 
        /// </summary>
        /// <remarks>
        /// This endpoint gives the status about the index and indexer.
        /// </remarks>
        /// <exception cref="Agravity.Public.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="portalId">If the search should be redirected to a specific portal. (optional)</param>
        /// <param name="operationIndex">Index associated with the operation.</param>
        /// <returns>SearchAdminStatus</returns>
        SearchAdminStatus HttpSearchAdminGetStatus(string portalId = default, int operationIndex = 0);

        /// <summary>
        /// 
        /// </summary>
        /// <remarks>
        /// This endpoint gives the status about the index and indexer.
        /// </remarks>
        /// <exception cref="Agravity.Public.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="portalId">If the search should be redirected to a specific portal. (optional)</param>
        /// <param name="operationIndex">Index associated with the operation.</param>
        /// <returns>ApiResponse of SearchAdminStatus</returns>
        ApiResponse<SearchAdminStatus> HttpSearchAdminGetStatusWithHttpInfo(string portalId = default, int operationIndex = 0);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IPublicSearchManagementApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// 
        /// </summary>
        /// <remarks>
        /// This endpoint returns one facet based on the search parameters.
        /// </remarks>
        /// <exception cref="Agravity.Public.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="name">The name of the facet.</param>
        /// <param name="s">The search string which should be found.</param>
        /// <param name="collectiontypeid">Limits the result on all collections from the given collectiontypeid parameter. (optional)</param>
        /// <param name="collectionid">Limits the result on collection id (and siblings). Will be overwritten by collectiontypeid parameter. (optional)</param>
        /// <param name="workspaceid">Limits the result on all collection types of the given workspace. Overwritten by collectiontypeid or collectionid parameter. (optional)</param>
        /// <param name="mode">Two modes supported: \&quot;any\&quot; or \&quot;all\&quot; search terms should be applied. (Only if Azure Search is enabled) (optional)</param>
        /// <param name="filter">Key value filter for filterable strings and string collections separated by special &#39;,,,&#39;. For date or numbers \&quot;&lt;\&quot;, \&quot;&#x3D;\&quot; and \&quot;&gt;\&quot; are possible. Mode influences AND (all) and OR (any) of all filters. Multiple filters are separated by semicolons. (Only if Azure Search is enabled) (optional)</param>
        /// <param name="scopefilter">Colon separated key value filter for additional scopes. It applies the same conventions as for filter parameter. (optional)</param>
        /// <param name="ids">Comma separated values list with all ids which should be returned. (optional)</param>
        /// <param name="portalId">If the search should be redirected to a specific portal. (optional)</param>
        /// <param name="operationIndex">Index associated with the operation.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of SearchFacet</returns>
        System.Threading.Tasks.Task<SearchFacet> HttpGetSearchFacetByNameAsync(string name, string s, string collectiontypeid = default, string collectionid = default, string workspaceid = default, string mode = default, string filter = default, string scopefilter = default, string ids = default, string portalId = default, int operationIndex = 0, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// 
        /// </summary>
        /// <remarks>
        /// This endpoint returns one facet based on the search parameters.
        /// </remarks>
        /// <exception cref="Agravity.Public.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="name">The name of the facet.</param>
        /// <param name="s">The search string which should be found.</param>
        /// <param name="collectiontypeid">Limits the result on all collections from the given collectiontypeid parameter. (optional)</param>
        /// <param name="collectionid">Limits the result on collection id (and siblings). Will be overwritten by collectiontypeid parameter. (optional)</param>
        /// <param name="workspaceid">Limits the result on all collection types of the given workspace. Overwritten by collectiontypeid or collectionid parameter. (optional)</param>
        /// <param name="mode">Two modes supported: \&quot;any\&quot; or \&quot;all\&quot; search terms should be applied. (Only if Azure Search is enabled) (optional)</param>
        /// <param name="filter">Key value filter for filterable strings and string collections separated by special &#39;,,,&#39;. For date or numbers \&quot;&lt;\&quot;, \&quot;&#x3D;\&quot; and \&quot;&gt;\&quot; are possible. Mode influences AND (all) and OR (any) of all filters. Multiple filters are separated by semicolons. (Only if Azure Search is enabled) (optional)</param>
        /// <param name="scopefilter">Colon separated key value filter for additional scopes. It applies the same conventions as for filter parameter. (optional)</param>
        /// <param name="ids">Comma separated values list with all ids which should be returned. (optional)</param>
        /// <param name="portalId">If the search should be redirected to a specific portal. (optional)</param>
        /// <param name="operationIndex">Index associated with the operation.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (SearchFacet)</returns>
        System.Threading.Tasks.Task<ApiResponse<SearchFacet>> HttpGetSearchFacetByNameWithHttpInfoAsync(string name, string s, string collectiontypeid = default, string collectionid = default, string workspaceid = default, string mode = default, string filter = default, string scopefilter = default, string ids = default, string portalId = default, int operationIndex = 0, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 
        /// </summary>
        /// <remarks>
        /// This endpoint returns a configured max amount of results for search terms using query parameters.
        /// </remarks>
        /// <exception cref="Agravity.Public.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="s">The search string which should be found.</param>
        /// <param name="limit">How many results should be returend. 0 is backend configuration limit. (optional)</param>
        /// <param name="skip">(default: 0) - Used for paging - how many items should be skipped before next limit results will be fetched. (optional)</param>
        /// <param name="collectiontypeid">Limits the result on all collections from the given collectiontypeid parameter. (optional)</param>
        /// <param name="collectionid">Limits the result on collection id (and siblings). Will be overwritten by collectiontypeid parameter. (optional)</param>
        /// <param name="workspaceid">Limits the result on all collection types of the given workspace. Overwritten by collectiontypeid or collectionid parameter. (optional)</param>
        /// <param name="mode">Two modes supported: \&quot;any\&quot; or \&quot;all\&quot; search terms should be applied. (Only if Azure Search is enabled) (optional)</param>
        /// <param name="expose">This will expose the thumbnail asset blob incl. URL with SAS Token. (optional)</param>
        /// <param name="filter">Colon separated key value filter for filterable strings and string collections. For date or numbers \&quot;&lt;\&quot;, \&quot;&#x3D;\&quot; and \&quot;&gt;\&quot; are possible. Mode influences AND (all) and OR (any) of all filters. Multiple filters are separated by semicolons. (Only if Azure Search is enabled) (optional)</param>
        /// <param name="broadness">Search Broadness: Can be 0, 1 or 2. (0 is the most exact search, 2 is the broadest search) (1, 2 is with AI) (optional)</param>
        /// <param name="relId">The ID of the relation which this search is limited to. (Only the assets in this relation are returend) (optional)</param>
        /// <param name="scopefilter">Colon separated key value filter for additional scopes. It applies the same conventions as for filter parameter. (optional)</param>
        /// <param name="orderby">Sortable fields can be used. For descendant sorting use leading \&quot;!\&quot;. (Only if Azure Search is enabled) (optional)</param>
        /// <param name="ids">Comma separated values list with all ids which should be returned. (optional)</param>
        /// <param name="portalId">If the search should be redirected to a specific portal. (optional)</param>
        /// <param name="translations">When default language should be returned and the translation dictionary is delivered. (Ignores the \&quot;Accept-Language\&quot; header) (optional)</param>
        /// <param name="acceptLanguage">The requested language of the response. If not matching it falls back to default language. (optional)</param>
        /// <param name="operationIndex">Index associated with the operation.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of SearchResult</returns>
        System.Threading.Tasks.Task<SearchResult> HttpGlobalSearchAsync(string s, int? limit = default, int? skip = default, string collectiontypeid = default, string collectionid = default, string workspaceid = default, string mode = default, bool? expose = default, string filter = default, int? broadness = default, string relId = default, string scopefilter = default, string orderby = default, string ids = default, string portalId = default, bool? translations = default, string acceptLanguage = default, int operationIndex = 0, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// 
        /// </summary>
        /// <remarks>
        /// This endpoint returns a configured max amount of results for search terms using query parameters.
        /// </remarks>
        /// <exception cref="Agravity.Public.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="s">The search string which should be found.</param>
        /// <param name="limit">How many results should be returend. 0 is backend configuration limit. (optional)</param>
        /// <param name="skip">(default: 0) - Used for paging - how many items should be skipped before next limit results will be fetched. (optional)</param>
        /// <param name="collectiontypeid">Limits the result on all collections from the given collectiontypeid parameter. (optional)</param>
        /// <param name="collectionid">Limits the result on collection id (and siblings). Will be overwritten by collectiontypeid parameter. (optional)</param>
        /// <param name="workspaceid">Limits the result on all collection types of the given workspace. Overwritten by collectiontypeid or collectionid parameter. (optional)</param>
        /// <param name="mode">Two modes supported: \&quot;any\&quot; or \&quot;all\&quot; search terms should be applied. (Only if Azure Search is enabled) (optional)</param>
        /// <param name="expose">This will expose the thumbnail asset blob incl. URL with SAS Token. (optional)</param>
        /// <param name="filter">Colon separated key value filter for filterable strings and string collections. For date or numbers \&quot;&lt;\&quot;, \&quot;&#x3D;\&quot; and \&quot;&gt;\&quot; are possible. Mode influences AND (all) and OR (any) of all filters. Multiple filters are separated by semicolons. (Only if Azure Search is enabled) (optional)</param>
        /// <param name="broadness">Search Broadness: Can be 0, 1 or 2. (0 is the most exact search, 2 is the broadest search) (1, 2 is with AI) (optional)</param>
        /// <param name="relId">The ID of the relation which this search is limited to. (Only the assets in this relation are returend) (optional)</param>
        /// <param name="scopefilter">Colon separated key value filter for additional scopes. It applies the same conventions as for filter parameter. (optional)</param>
        /// <param name="orderby">Sortable fields can be used. For descendant sorting use leading \&quot;!\&quot;. (Only if Azure Search is enabled) (optional)</param>
        /// <param name="ids">Comma separated values list with all ids which should be returned. (optional)</param>
        /// <param name="portalId">If the search should be redirected to a specific portal. (optional)</param>
        /// <param name="translations">When default language should be returned and the translation dictionary is delivered. (Ignores the \&quot;Accept-Language\&quot; header) (optional)</param>
        /// <param name="acceptLanguage">The requested language of the response. If not matching it falls back to default language. (optional)</param>
        /// <param name="operationIndex">Index associated with the operation.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (SearchResult)</returns>
        System.Threading.Tasks.Task<ApiResponse<SearchResult>> HttpGlobalSearchWithHttpInfoAsync(string s, int? limit = default, int? skip = default, string collectiontypeid = default, string collectionid = default, string workspaceid = default, string mode = default, bool? expose = default, string filter = default, int? broadness = default, string relId = default, string scopefilter = default, string orderby = default, string ids = default, string portalId = default, bool? translations = default, string acceptLanguage = default, int operationIndex = 0, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 
        /// </summary>
        /// <remarks>
        /// This endpoint returns a configured max amount of results for search options in the request body.
        /// </remarks>
        /// <exception cref="Agravity.Public.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="azSearchOptions">Search options for the request body.</param>
        /// <param name="translations">When default language should be returned and the translation dictionary is delivered. (Ignores the \&quot;Accept-Language\&quot; header) (optional)</param>
        /// <param name="acceptLanguage">The requested language of the response. If not matching it falls back to default language. (optional)</param>
        /// <param name="expose">This will expose the thumbnail asset blob incl. URL with SAS Token. (optional)</param>
        /// <param name="operationIndex">Index associated with the operation.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of SearchResult</returns>
        System.Threading.Tasks.Task<SearchResult> HttpGlobalSearchPostAsync(AzSearchOptions azSearchOptions, bool? translations = default, string acceptLanguage = default, bool? expose = default, int operationIndex = 0, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// 
        /// </summary>
        /// <remarks>
        /// This endpoint returns a configured max amount of results for search options in the request body.
        /// </remarks>
        /// <exception cref="Agravity.Public.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="azSearchOptions">Search options for the request body.</param>
        /// <param name="translations">When default language should be returned and the translation dictionary is delivered. (Ignores the \&quot;Accept-Language\&quot; header) (optional)</param>
        /// <param name="acceptLanguage">The requested language of the response. If not matching it falls back to default language. (optional)</param>
        /// <param name="expose">This will expose the thumbnail asset blob incl. URL with SAS Token. (optional)</param>
        /// <param name="operationIndex">Index associated with the operation.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (SearchResult)</returns>
        System.Threading.Tasks.Task<ApiResponse<SearchResult>> HttpGlobalSearchPostWithHttpInfoAsync(AzSearchOptions azSearchOptions, bool? translations = default, string acceptLanguage = default, bool? expose = default, int operationIndex = 0, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 
        /// </summary>
        /// <remarks>
        /// This endpoint gives the status about the index and indexer.
        /// </remarks>
        /// <exception cref="Agravity.Public.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="portalId">If the search should be redirected to a specific portal. (optional)</param>
        /// <param name="operationIndex">Index associated with the operation.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of SearchAdminStatus</returns>
        System.Threading.Tasks.Task<SearchAdminStatus> HttpSearchAdminGetStatusAsync(string portalId = default, int operationIndex = 0, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// 
        /// </summary>
        /// <remarks>
        /// This endpoint gives the status about the index and indexer.
        /// </remarks>
        /// <exception cref="Agravity.Public.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="portalId">If the search should be redirected to a specific portal. (optional)</param>
        /// <param name="operationIndex">Index associated with the operation.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (SearchAdminStatus)</returns>
        System.Threading.Tasks.Task<ApiResponse<SearchAdminStatus>> HttpSearchAdminGetStatusWithHttpInfoAsync(string portalId = default, int operationIndex = 0, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IPublicSearchManagementApi : IPublicSearchManagementApiSync, IPublicSearchManagementApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class PublicSearchManagementApi : IPublicSearchManagementApi
    {
        private Agravity.Public.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicSearchManagementApi"/> class.
        /// </summary>
        /// <returns></returns>
        public PublicSearchManagementApi() : this((string)null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicSearchManagementApi"/> class.
        /// </summary>
        /// <returns></returns>
        public PublicSearchManagementApi(string basePath)
        {
            this.Configuration = Agravity.Public.Client.Configuration.MergeConfigurations(
                Agravity.Public.Client.GlobalConfiguration.Instance,
                new Agravity.Public.Client.Configuration { BasePath = basePath }
            );
            this.Client = new Agravity.Public.Client.ApiClient(this.Configuration.BasePath);
            this.AsynchronousClient = new Agravity.Public.Client.ApiClient(this.Configuration.BasePath);
            this.ExceptionFactory = Agravity.Public.Client.Configuration.DefaultExceptionFactory;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicSearchManagementApi"/> class
        /// using Configuration object
        /// </summary>
        /// <param name="configuration">An instance of Configuration</param>
        /// <returns></returns>
        public PublicSearchManagementApi(Agravity.Public.Client.Configuration configuration)
        {
            if (configuration == null) throw new ArgumentNullException("configuration");

            this.Configuration = Agravity.Public.Client.Configuration.MergeConfigurations(
                Agravity.Public.Client.GlobalConfiguration.Instance,
                configuration
            );
            this.Client = new Agravity.Public.Client.ApiClient(this.Configuration.BasePath);
            this.AsynchronousClient = new Agravity.Public.Client.ApiClient(this.Configuration.BasePath);
            ExceptionFactory = Agravity.Public.Client.Configuration.DefaultExceptionFactory;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicSearchManagementApi"/> class
        /// using a Configuration object and client instance.
        /// </summary>
        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        /// <param name="configuration">The configuration object.</param>
        public PublicSearchManagementApi(Agravity.Public.Client.ISynchronousClient client, Agravity.Public.Client.IAsynchronousClient asyncClient, Agravity.Public.Client.IReadableConfiguration configuration)
        {
            if (client == null) throw new ArgumentNullException("client");
            if (asyncClient == null) throw new ArgumentNullException("asyncClient");
            if (configuration == null) throw new ArgumentNullException("configuration");

            this.Client = client;
            this.AsynchronousClient = asyncClient;
            this.Configuration = configuration;
            this.ExceptionFactory = Agravity.Public.Client.Configuration.DefaultExceptionFactory;
        }

        /// <summary>
        /// The client for accessing this underlying API asynchronously.
        /// </summary>
        public Agravity.Public.Client.IAsynchronousClient AsynchronousClient { get; set; }

        /// <summary>
        /// The client for accessing this underlying API synchronously.
        /// </summary>
        public Agravity.Public.Client.ISynchronousClient Client { get; set; }

        /// <summary>
        /// Gets the base path of the API client.
        /// </summary>
        /// <value>The base path</value>
        public string GetBasePath()
        {
            return this.Configuration.BasePath;
        }

        /// <summary>
        /// Gets or sets the configuration object
        /// </summary>
        /// <value>An instance of the Configuration</value>
        public Agravity.Public.Client.IReadableConfiguration Configuration { get; set; }

        /// <summary>
        /// Provides a factory method hook for the creation of exceptions.
        /// </summary>
        public Agravity.Public.Client.ExceptionFactory ExceptionFactory
        {
            get
            {
                if (_exceptionFactory != null && _exceptionFactory.GetInvocationList().Length > 1)
                {
                    throw new InvalidOperationException("Multicast delegate for ExceptionFactory is unsupported.");
                }
                return _exceptionFactory;
            }
            set { _exceptionFactory = value; }
        }

        /// <summary>
        ///  This endpoint returns one facet based on the search parameters.
        /// </summary>
        /// <exception cref="Agravity.Public.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="name">The name of the facet.</param>
        /// <param name="s">The search string which should be found.</param>
        /// <param name="collectiontypeid">Limits the result on all collections from the given collectiontypeid parameter. (optional)</param>
        /// <param name="collectionid">Limits the result on collection id (and siblings). Will be overwritten by collectiontypeid parameter. (optional)</param>
        /// <param name="workspaceid">Limits the result on all collection types of the given workspace. Overwritten by collectiontypeid or collectionid parameter. (optional)</param>
        /// <param name="mode">Two modes supported: \&quot;any\&quot; or \&quot;all\&quot; search terms should be applied. (Only if Azure Search is enabled) (optional)</param>
        /// <param name="filter">Key value filter for filterable strings and string collections separated by special &#39;,,,&#39;. For date or numbers \&quot;&lt;\&quot;, \&quot;&#x3D;\&quot; and \&quot;&gt;\&quot; are possible. Mode influences AND (all) and OR (any) of all filters. Multiple filters are separated by semicolons. (Only if Azure Search is enabled) (optional)</param>
        /// <param name="scopefilter">Colon separated key value filter for additional scopes. It applies the same conventions as for filter parameter. (optional)</param>
        /// <param name="ids">Comma separated values list with all ids which should be returned. (optional)</param>
        /// <param name="portalId">If the search should be redirected to a specific portal. (optional)</param>
        /// <param name="operationIndex">Index associated with the operation.</param>
        /// <returns>SearchFacet</returns>
        public SearchFacet HttpGetSearchFacetByName(string name, string s, string collectiontypeid = default, string collectionid = default, string workspaceid = default, string mode = default, string filter = default, string scopefilter = default, string ids = default, string portalId = default, int operationIndex = 0)
        {
            Agravity.Public.Client.ApiResponse<SearchFacet> localVarResponse = HttpGetSearchFacetByNameWithHttpInfo(name, s, collectiontypeid, collectionid, workspaceid, mode, filter, scopefilter, ids, portalId);
            return localVarResponse.Data;
        }

        /// <summary>
        ///  This endpoint returns one facet based on the search parameters.
        /// </summary>
        /// <exception cref="Agravity.Public.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="name">The name of the facet.</param>
        /// <param name="s">The search string which should be found.</param>
        /// <param name="collectiontypeid">Limits the result on all collections from the given collectiontypeid parameter. (optional)</param>
        /// <param name="collectionid">Limits the result on collection id (and siblings). Will be overwritten by collectiontypeid parameter. (optional)</param>
        /// <param name="workspaceid">Limits the result on all collection types of the given workspace. Overwritten by collectiontypeid or collectionid parameter. (optional)</param>
        /// <param name="mode">Two modes supported: \&quot;any\&quot; or \&quot;all\&quot; search terms should be applied. (Only if Azure Search is enabled) (optional)</param>
        /// <param name="filter">Key value filter for filterable strings and string collections separated by special &#39;,,,&#39;. For date or numbers \&quot;&lt;\&quot;, \&quot;&#x3D;\&quot; and \&quot;&gt;\&quot; are possible. Mode influences AND (all) and OR (any) of all filters. Multiple filters are separated by semicolons. (Only if Azure Search is enabled) (optional)</param>
        /// <param name="scopefilter">Colon separated key value filter for additional scopes. It applies the same conventions as for filter parameter. (optional)</param>
        /// <param name="ids">Comma separated values list with all ids which should be returned. (optional)</param>
        /// <param name="portalId">If the search should be redirected to a specific portal. (optional)</param>
        /// <param name="operationIndex">Index associated with the operation.</param>
        /// <returns>ApiResponse of SearchFacet</returns>
        public Agravity.Public.Client.ApiResponse<SearchFacet> HttpGetSearchFacetByNameWithHttpInfo(string name, string s, string collectiontypeid = default, string collectionid = default, string workspaceid = default, string mode = default, string filter = default, string scopefilter = default, string ids = default, string portalId = default, int operationIndex = 0)
        {
            // verify the required parameter 'name' is set
            if (name == null)
            {
                throw new Agravity.Public.Client.ApiException(400, "Missing required parameter 'name' when calling PublicSearchManagementApi->HttpGetSearchFacetByName");
            }

            // verify the required parameter 's' is set
            if (s == null)
            {
                throw new Agravity.Public.Client.ApiException(400, "Missing required parameter 's' when calling PublicSearchManagementApi->HttpGetSearchFacetByName");
            }

            Agravity.Public.Client.RequestOptions localVarRequestOptions = new Agravity.Public.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = Agravity.Public.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            var localVarMultipartFormData = localVarContentType == "multipart/form-data";
            if (localVarContentType != null)
            {
                localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);
            }

            var localVarAccept = Agravity.Public.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null)
            {
                localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);
            }

            localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "name", name));
            localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "s", s));
            if (collectiontypeid != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "collectiontypeid", collectiontypeid));
            }
            if (collectionid != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "collectionid", collectionid));
            }
            if (workspaceid != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "workspaceid", workspaceid));
            }
            if (mode != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "mode", mode));
            }
            if (filter != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "filter", filter));
            }
            if (scopefilter != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "scopefilter", scopefilter));
            }
            if (ids != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "ids", ids));
            }
            if (portalId != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "portal_id", portalId));
            }

            localVarRequestOptions.Operation = "PublicSearchManagementApi.HttpGetSearchFacetByName";
            localVarRequestOptions.OperationIndex = operationIndex;

            // authentication (function_key) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("x-functions-key")))
            {
                localVarRequestOptions.HeaderParameters.Add("x-functions-key", this.Configuration.GetApiKeyWithPrefix("x-functions-key"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<SearchFacet>("/search/facet", localVarRequestOptions, this.Configuration);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("HttpGetSearchFacetByName", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }

            return localVarResponse;
        }

        /// <summary>
        ///  This endpoint returns one facet based on the search parameters.
        /// </summary>
        /// <exception cref="Agravity.Public.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="name">The name of the facet.</param>
        /// <param name="s">The search string which should be found.</param>
        /// <param name="collectiontypeid">Limits the result on all collections from the given collectiontypeid parameter. (optional)</param>
        /// <param name="collectionid">Limits the result on collection id (and siblings). Will be overwritten by collectiontypeid parameter. (optional)</param>
        /// <param name="workspaceid">Limits the result on all collection types of the given workspace. Overwritten by collectiontypeid or collectionid parameter. (optional)</param>
        /// <param name="mode">Two modes supported: \&quot;any\&quot; or \&quot;all\&quot; search terms should be applied. (Only if Azure Search is enabled) (optional)</param>
        /// <param name="filter">Key value filter for filterable strings and string collections separated by special &#39;,,,&#39;. For date or numbers \&quot;&lt;\&quot;, \&quot;&#x3D;\&quot; and \&quot;&gt;\&quot; are possible. Mode influences AND (all) and OR (any) of all filters. Multiple filters are separated by semicolons. (Only if Azure Search is enabled) (optional)</param>
        /// <param name="scopefilter">Colon separated key value filter for additional scopes. It applies the same conventions as for filter parameter. (optional)</param>
        /// <param name="ids">Comma separated values list with all ids which should be returned. (optional)</param>
        /// <param name="portalId">If the search should be redirected to a specific portal. (optional)</param>
        /// <param name="operationIndex">Index associated with the operation.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of SearchFacet</returns>
        public async System.Threading.Tasks.Task<SearchFacet> HttpGetSearchFacetByNameAsync(string name, string s, string collectiontypeid = default, string collectionid = default, string workspaceid = default, string mode = default, string filter = default, string scopefilter = default, string ids = default, string portalId = default, int operationIndex = 0, System.Threading.CancellationToken cancellationToken = default)
        {
            Agravity.Public.Client.ApiResponse<SearchFacet> localVarResponse = await HttpGetSearchFacetByNameWithHttpInfoAsync(name, s, collectiontypeid, collectionid, workspaceid, mode, filter, scopefilter, ids, portalId, operationIndex, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        ///  This endpoint returns one facet based on the search parameters.
        /// </summary>
        /// <exception cref="Agravity.Public.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="name">The name of the facet.</param>
        /// <param name="s">The search string which should be found.</param>
        /// <param name="collectiontypeid">Limits the result on all collections from the given collectiontypeid parameter. (optional)</param>
        /// <param name="collectionid">Limits the result on collection id (and siblings). Will be overwritten by collectiontypeid parameter. (optional)</param>
        /// <param name="workspaceid">Limits the result on all collection types of the given workspace. Overwritten by collectiontypeid or collectionid parameter. (optional)</param>
        /// <param name="mode">Two modes supported: \&quot;any\&quot; or \&quot;all\&quot; search terms should be applied. (Only if Azure Search is enabled) (optional)</param>
        /// <param name="filter">Key value filter for filterable strings and string collections separated by special &#39;,,,&#39;. For date or numbers \&quot;&lt;\&quot;, \&quot;&#x3D;\&quot; and \&quot;&gt;\&quot; are possible. Mode influences AND (all) and OR (any) of all filters. Multiple filters are separated by semicolons. (Only if Azure Search is enabled) (optional)</param>
        /// <param name="scopefilter">Colon separated key value filter for additional scopes. It applies the same conventions as for filter parameter. (optional)</param>
        /// <param name="ids">Comma separated values list with all ids which should be returned. (optional)</param>
        /// <param name="portalId">If the search should be redirected to a specific portal. (optional)</param>
        /// <param name="operationIndex">Index associated with the operation.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (SearchFacet)</returns>
        public async System.Threading.Tasks.Task<Agravity.Public.Client.ApiResponse<SearchFacet>> HttpGetSearchFacetByNameWithHttpInfoAsync(string name, string s, string collectiontypeid = default, string collectionid = default, string workspaceid = default, string mode = default, string filter = default, string scopefilter = default, string ids = default, string portalId = default, int operationIndex = 0, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'name' is set
            if (name == null)
            {
                throw new Agravity.Public.Client.ApiException(400, "Missing required parameter 'name' when calling PublicSearchManagementApi->HttpGetSearchFacetByName");
            }

            // verify the required parameter 's' is set
            if (s == null)
            {
                throw new Agravity.Public.Client.ApiException(400, "Missing required parameter 's' when calling PublicSearchManagementApi->HttpGetSearchFacetByName");
            }


            Agravity.Public.Client.RequestOptions localVarRequestOptions = new Agravity.Public.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = Agravity.Public.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null)
            {
                localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);
            }

            var localVarAccept = Agravity.Public.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null)
            {
                localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);
            }

            localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "name", name));
            localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "s", s));
            if (collectiontypeid != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "collectiontypeid", collectiontypeid));
            }
            if (collectionid != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "collectionid", collectionid));
            }
            if (workspaceid != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "workspaceid", workspaceid));
            }
            if (mode != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "mode", mode));
            }
            if (filter != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "filter", filter));
            }
            if (scopefilter != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "scopefilter", scopefilter));
            }
            if (ids != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "ids", ids));
            }
            if (portalId != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "portal_id", portalId));
            }

            localVarRequestOptions.Operation = "PublicSearchManagementApi.HttpGetSearchFacetByName";
            localVarRequestOptions.OperationIndex = operationIndex;

            // authentication (function_key) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("x-functions-key")))
            {
                localVarRequestOptions.HeaderParameters.Add("x-functions-key", this.Configuration.GetApiKeyWithPrefix("x-functions-key"));
            }

            // make the HTTP request
            var localVarResponse = await this.AsynchronousClient.GetAsync<SearchFacet>("/search/facet", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("HttpGetSearchFacetByName", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }

            return localVarResponse;
        }

        /// <summary>
        ///  This endpoint returns a configured max amount of results for search terms using query parameters.
        /// </summary>
        /// <exception cref="Agravity.Public.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="s">The search string which should be found.</param>
        /// <param name="limit">How many results should be returend. 0 is backend configuration limit. (optional)</param>
        /// <param name="skip">(default: 0) - Used for paging - how many items should be skipped before next limit results will be fetched. (optional)</param>
        /// <param name="collectiontypeid">Limits the result on all collections from the given collectiontypeid parameter. (optional)</param>
        /// <param name="collectionid">Limits the result on collection id (and siblings). Will be overwritten by collectiontypeid parameter. (optional)</param>
        /// <param name="workspaceid">Limits the result on all collection types of the given workspace. Overwritten by collectiontypeid or collectionid parameter. (optional)</param>
        /// <param name="mode">Two modes supported: \&quot;any\&quot; or \&quot;all\&quot; search terms should be applied. (Only if Azure Search is enabled) (optional)</param>
        /// <param name="expose">This will expose the thumbnail asset blob incl. URL with SAS Token. (optional)</param>
        /// <param name="filter">Colon separated key value filter for filterable strings and string collections. For date or numbers \&quot;&lt;\&quot;, \&quot;&#x3D;\&quot; and \&quot;&gt;\&quot; are possible. Mode influences AND (all) and OR (any) of all filters. Multiple filters are separated by semicolons. (Only if Azure Search is enabled) (optional)</param>
        /// <param name="broadness">Search Broadness: Can be 0, 1 or 2. (0 is the most exact search, 2 is the broadest search) (1, 2 is with AI) (optional)</param>
        /// <param name="relId">The ID of the relation which this search is limited to. (Only the assets in this relation are returend) (optional)</param>
        /// <param name="scopefilter">Colon separated key value filter for additional scopes. It applies the same conventions as for filter parameter. (optional)</param>
        /// <param name="orderby">Sortable fields can be used. For descendant sorting use leading \&quot;!\&quot;. (Only if Azure Search is enabled) (optional)</param>
        /// <param name="ids">Comma separated values list with all ids which should be returned. (optional)</param>
        /// <param name="portalId">If the search should be redirected to a specific portal. (optional)</param>
        /// <param name="translations">When default language should be returned and the translation dictionary is delivered. (Ignores the \&quot;Accept-Language\&quot; header) (optional)</param>
        /// <param name="acceptLanguage">The requested language of the response. If not matching it falls back to default language. (optional)</param>
        /// <param name="operationIndex">Index associated with the operation.</param>
        /// <returns>SearchResult</returns>
        public SearchResult HttpGlobalSearch(string s, int? limit = default, int? skip = default, string collectiontypeid = default, string collectionid = default, string workspaceid = default, string mode = default, bool? expose = default, string filter = default, int? broadness = default, string relId = default, string scopefilter = default, string orderby = default, string ids = default, string portalId = default, bool? translations = default, string acceptLanguage = default, int operationIndex = 0)
        {
            Agravity.Public.Client.ApiResponse<SearchResult> localVarResponse = HttpGlobalSearchWithHttpInfo(s, limit, skip, collectiontypeid, collectionid, workspaceid, mode, expose, filter, broadness, relId, scopefilter, orderby, ids, portalId, translations, acceptLanguage);
            return localVarResponse.Data;
        }

        /// <summary>
        ///  This endpoint returns a configured max amount of results for search terms using query parameters.
        /// </summary>
        /// <exception cref="Agravity.Public.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="s">The search string which should be found.</param>
        /// <param name="limit">How many results should be returend. 0 is backend configuration limit. (optional)</param>
        /// <param name="skip">(default: 0) - Used for paging - how many items should be skipped before next limit results will be fetched. (optional)</param>
        /// <param name="collectiontypeid">Limits the result on all collections from the given collectiontypeid parameter. (optional)</param>
        /// <param name="collectionid">Limits the result on collection id (and siblings). Will be overwritten by collectiontypeid parameter. (optional)</param>
        /// <param name="workspaceid">Limits the result on all collection types of the given workspace. Overwritten by collectiontypeid or collectionid parameter. (optional)</param>
        /// <param name="mode">Two modes supported: \&quot;any\&quot; or \&quot;all\&quot; search terms should be applied. (Only if Azure Search is enabled) (optional)</param>
        /// <param name="expose">This will expose the thumbnail asset blob incl. URL with SAS Token. (optional)</param>
        /// <param name="filter">Colon separated key value filter for filterable strings and string collections. For date or numbers \&quot;&lt;\&quot;, \&quot;&#x3D;\&quot; and \&quot;&gt;\&quot; are possible. Mode influences AND (all) and OR (any) of all filters. Multiple filters are separated by semicolons. (Only if Azure Search is enabled) (optional)</param>
        /// <param name="broadness">Search Broadness: Can be 0, 1 or 2. (0 is the most exact search, 2 is the broadest search) (1, 2 is with AI) (optional)</param>
        /// <param name="relId">The ID of the relation which this search is limited to. (Only the assets in this relation are returend) (optional)</param>
        /// <param name="scopefilter">Colon separated key value filter for additional scopes. It applies the same conventions as for filter parameter. (optional)</param>
        /// <param name="orderby">Sortable fields can be used. For descendant sorting use leading \&quot;!\&quot;. (Only if Azure Search is enabled) (optional)</param>
        /// <param name="ids">Comma separated values list with all ids which should be returned. (optional)</param>
        /// <param name="portalId">If the search should be redirected to a specific portal. (optional)</param>
        /// <param name="translations">When default language should be returned and the translation dictionary is delivered. (Ignores the \&quot;Accept-Language\&quot; header) (optional)</param>
        /// <param name="acceptLanguage">The requested language of the response. If not matching it falls back to default language. (optional)</param>
        /// <param name="operationIndex">Index associated with the operation.</param>
        /// <returns>ApiResponse of SearchResult</returns>
        public Agravity.Public.Client.ApiResponse<SearchResult> HttpGlobalSearchWithHttpInfo(string s, int? limit = default, int? skip = default, string collectiontypeid = default, string collectionid = default, string workspaceid = default, string mode = default, bool? expose = default, string filter = default, int? broadness = default, string relId = default, string scopefilter = default, string orderby = default, string ids = default, string portalId = default, bool? translations = default, string acceptLanguage = default, int operationIndex = 0)
        {
            // verify the required parameter 's' is set
            if (s == null)
            {
                throw new Agravity.Public.Client.ApiException(400, "Missing required parameter 's' when calling PublicSearchManagementApi->HttpGlobalSearch");
            }

            Agravity.Public.Client.RequestOptions localVarRequestOptions = new Agravity.Public.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = Agravity.Public.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            var localVarMultipartFormData = localVarContentType == "multipart/form-data";
            if (localVarContentType != null)
            {
                localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);
            }

            var localVarAccept = Agravity.Public.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null)
            {
                localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);
            }

            localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "s", s));
            if (limit != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "limit", limit));
            }
            if (skip != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "skip", skip));
            }
            if (collectiontypeid != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "collectiontypeid", collectiontypeid));
            }
            if (collectionid != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "collectionid", collectionid));
            }
            if (workspaceid != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "workspaceid", workspaceid));
            }
            if (mode != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "mode", mode));
            }
            if (expose != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "expose", expose));
            }
            if (filter != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "filter", filter));
            }
            if (broadness != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "broadness", broadness));
            }
            if (relId != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "rel_id", relId));
            }
            if (scopefilter != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "scopefilter", scopefilter));
            }
            if (orderby != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "orderby", orderby));
            }
            if (ids != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "ids", ids));
            }
            if (portalId != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "portal_id", portalId));
            }
            if (translations != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "translations", translations));
            }
            if (acceptLanguage != null)
            {
                localVarRequestOptions.HeaderParameters.Add("Accept-Language", Agravity.Public.Client.ClientUtils.ParameterToString(acceptLanguage)); // header parameter
            }

            localVarRequestOptions.Operation = "PublicSearchManagementApi.HttpGlobalSearch";
            localVarRequestOptions.OperationIndex = operationIndex;

            // authentication (function_key) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("x-functions-key")))
            {
                localVarRequestOptions.HeaderParameters.Add("x-functions-key", this.Configuration.GetApiKeyWithPrefix("x-functions-key"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<SearchResult>("/search", localVarRequestOptions, this.Configuration);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("HttpGlobalSearch", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }

            return localVarResponse;
        }

        /// <summary>
        ///  This endpoint returns a configured max amount of results for search terms using query parameters.
        /// </summary>
        /// <exception cref="Agravity.Public.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="s">The search string which should be found.</param>
        /// <param name="limit">How many results should be returend. 0 is backend configuration limit. (optional)</param>
        /// <param name="skip">(default: 0) - Used for paging - how many items should be skipped before next limit results will be fetched. (optional)</param>
        /// <param name="collectiontypeid">Limits the result on all collections from the given collectiontypeid parameter. (optional)</param>
        /// <param name="collectionid">Limits the result on collection id (and siblings). Will be overwritten by collectiontypeid parameter. (optional)</param>
        /// <param name="workspaceid">Limits the result on all collection types of the given workspace. Overwritten by collectiontypeid or collectionid parameter. (optional)</param>
        /// <param name="mode">Two modes supported: \&quot;any\&quot; or \&quot;all\&quot; search terms should be applied. (Only if Azure Search is enabled) (optional)</param>
        /// <param name="expose">This will expose the thumbnail asset blob incl. URL with SAS Token. (optional)</param>
        /// <param name="filter">Colon separated key value filter for filterable strings and string collections. For date or numbers \&quot;&lt;\&quot;, \&quot;&#x3D;\&quot; and \&quot;&gt;\&quot; are possible. Mode influences AND (all) and OR (any) of all filters. Multiple filters are separated by semicolons. (Only if Azure Search is enabled) (optional)</param>
        /// <param name="broadness">Search Broadness: Can be 0, 1 or 2. (0 is the most exact search, 2 is the broadest search) (1, 2 is with AI) (optional)</param>
        /// <param name="relId">The ID of the relation which this search is limited to. (Only the assets in this relation are returend) (optional)</param>
        /// <param name="scopefilter">Colon separated key value filter for additional scopes. It applies the same conventions as for filter parameter. (optional)</param>
        /// <param name="orderby">Sortable fields can be used. For descendant sorting use leading \&quot;!\&quot;. (Only if Azure Search is enabled) (optional)</param>
        /// <param name="ids">Comma separated values list with all ids which should be returned. (optional)</param>
        /// <param name="portalId">If the search should be redirected to a specific portal. (optional)</param>
        /// <param name="translations">When default language should be returned and the translation dictionary is delivered. (Ignores the \&quot;Accept-Language\&quot; header) (optional)</param>
        /// <param name="acceptLanguage">The requested language of the response. If not matching it falls back to default language. (optional)</param>
        /// <param name="operationIndex">Index associated with the operation.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of SearchResult</returns>
        public async System.Threading.Tasks.Task<SearchResult> HttpGlobalSearchAsync(string s, int? limit = default, int? skip = default, string collectiontypeid = default, string collectionid = default, string workspaceid = default, string mode = default, bool? expose = default, string filter = default, int? broadness = default, string relId = default, string scopefilter = default, string orderby = default, string ids = default, string portalId = default, bool? translations = default, string acceptLanguage = default, int operationIndex = 0, System.Threading.CancellationToken cancellationToken = default)
        {
            Agravity.Public.Client.ApiResponse<SearchResult> localVarResponse = await HttpGlobalSearchWithHttpInfoAsync(s, limit, skip, collectiontypeid, collectionid, workspaceid, mode, expose, filter, broadness, relId, scopefilter, orderby, ids, portalId, translations, acceptLanguage, operationIndex, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        ///  This endpoint returns a configured max amount of results for search terms using query parameters.
        /// </summary>
        /// <exception cref="Agravity.Public.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="s">The search string which should be found.</param>
        /// <param name="limit">How many results should be returend. 0 is backend configuration limit. (optional)</param>
        /// <param name="skip">(default: 0) - Used for paging - how many items should be skipped before next limit results will be fetched. (optional)</param>
        /// <param name="collectiontypeid">Limits the result on all collections from the given collectiontypeid parameter. (optional)</param>
        /// <param name="collectionid">Limits the result on collection id (and siblings). Will be overwritten by collectiontypeid parameter. (optional)</param>
        /// <param name="workspaceid">Limits the result on all collection types of the given workspace. Overwritten by collectiontypeid or collectionid parameter. (optional)</param>
        /// <param name="mode">Two modes supported: \&quot;any\&quot; or \&quot;all\&quot; search terms should be applied. (Only if Azure Search is enabled) (optional)</param>
        /// <param name="expose">This will expose the thumbnail asset blob incl. URL with SAS Token. (optional)</param>
        /// <param name="filter">Colon separated key value filter for filterable strings and string collections. For date or numbers \&quot;&lt;\&quot;, \&quot;&#x3D;\&quot; and \&quot;&gt;\&quot; are possible. Mode influences AND (all) and OR (any) of all filters. Multiple filters are separated by semicolons. (Only if Azure Search is enabled) (optional)</param>
        /// <param name="broadness">Search Broadness: Can be 0, 1 or 2. (0 is the most exact search, 2 is the broadest search) (1, 2 is with AI) (optional)</param>
        /// <param name="relId">The ID of the relation which this search is limited to. (Only the assets in this relation are returend) (optional)</param>
        /// <param name="scopefilter">Colon separated key value filter for additional scopes. It applies the same conventions as for filter parameter. (optional)</param>
        /// <param name="orderby">Sortable fields can be used. For descendant sorting use leading \&quot;!\&quot;. (Only if Azure Search is enabled) (optional)</param>
        /// <param name="ids">Comma separated values list with all ids which should be returned. (optional)</param>
        /// <param name="portalId">If the search should be redirected to a specific portal. (optional)</param>
        /// <param name="translations">When default language should be returned and the translation dictionary is delivered. (Ignores the \&quot;Accept-Language\&quot; header) (optional)</param>
        /// <param name="acceptLanguage">The requested language of the response. If not matching it falls back to default language. (optional)</param>
        /// <param name="operationIndex">Index associated with the operation.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (SearchResult)</returns>
        public async System.Threading.Tasks.Task<Agravity.Public.Client.ApiResponse<SearchResult>> HttpGlobalSearchWithHttpInfoAsync(string s, int? limit = default, int? skip = default, string collectiontypeid = default, string collectionid = default, string workspaceid = default, string mode = default, bool? expose = default, string filter = default, int? broadness = default, string relId = default, string scopefilter = default, string orderby = default, string ids = default, string portalId = default, bool? translations = default, string acceptLanguage = default, int operationIndex = 0, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 's' is set
            if (s == null)
            {
                throw new Agravity.Public.Client.ApiException(400, "Missing required parameter 's' when calling PublicSearchManagementApi->HttpGlobalSearch");
            }


            Agravity.Public.Client.RequestOptions localVarRequestOptions = new Agravity.Public.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = Agravity.Public.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null)
            {
                localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);
            }

            var localVarAccept = Agravity.Public.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null)
            {
                localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);
            }

            localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "s", s));
            if (limit != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "limit", limit));
            }
            if (skip != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "skip", skip));
            }
            if (collectiontypeid != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "collectiontypeid", collectiontypeid));
            }
            if (collectionid != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "collectionid", collectionid));
            }
            if (workspaceid != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "workspaceid", workspaceid));
            }
            if (mode != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "mode", mode));
            }
            if (expose != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "expose", expose));
            }
            if (filter != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "filter", filter));
            }
            if (broadness != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "broadness", broadness));
            }
            if (relId != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "rel_id", relId));
            }
            if (scopefilter != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "scopefilter", scopefilter));
            }
            if (orderby != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "orderby", orderby));
            }
            if (ids != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "ids", ids));
            }
            if (portalId != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "portal_id", portalId));
            }
            if (translations != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "translations", translations));
            }
            if (acceptLanguage != null)
            {
                localVarRequestOptions.HeaderParameters.Add("Accept-Language", Agravity.Public.Client.ClientUtils.ParameterToString(acceptLanguage)); // header parameter
            }

            localVarRequestOptions.Operation = "PublicSearchManagementApi.HttpGlobalSearch";
            localVarRequestOptions.OperationIndex = operationIndex;

            // authentication (function_key) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("x-functions-key")))
            {
                localVarRequestOptions.HeaderParameters.Add("x-functions-key", this.Configuration.GetApiKeyWithPrefix("x-functions-key"));
            }

            // make the HTTP request
            var localVarResponse = await this.AsynchronousClient.GetAsync<SearchResult>("/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("HttpGlobalSearch", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }

            return localVarResponse;
        }

        /// <summary>
        ///  This endpoint returns a configured max amount of results for search options in the request body.
        /// </summary>
        /// <exception cref="Agravity.Public.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="azSearchOptions">Search options for the request body.</param>
        /// <param name="translations">When default language should be returned and the translation dictionary is delivered. (Ignores the \&quot;Accept-Language\&quot; header) (optional)</param>
        /// <param name="acceptLanguage">The requested language of the response. If not matching it falls back to default language. (optional)</param>
        /// <param name="expose">This will expose the thumbnail asset blob incl. URL with SAS Token. (optional)</param>
        /// <param name="operationIndex">Index associated with the operation.</param>
        /// <returns>SearchResult</returns>
        public SearchResult HttpGlobalSearchPost(AzSearchOptions azSearchOptions, bool? translations = default, string acceptLanguage = default, bool? expose = default, int operationIndex = 0)
        {
            Agravity.Public.Client.ApiResponse<SearchResult> localVarResponse = HttpGlobalSearchPostWithHttpInfo(azSearchOptions, translations, acceptLanguage, expose);
            return localVarResponse.Data;
        }

        /// <summary>
        ///  This endpoint returns a configured max amount of results for search options in the request body.
        /// </summary>
        /// <exception cref="Agravity.Public.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="azSearchOptions">Search options for the request body.</param>
        /// <param name="translations">When default language should be returned and the translation dictionary is delivered. (Ignores the \&quot;Accept-Language\&quot; header) (optional)</param>
        /// <param name="acceptLanguage">The requested language of the response. If not matching it falls back to default language. (optional)</param>
        /// <param name="expose">This will expose the thumbnail asset blob incl. URL with SAS Token. (optional)</param>
        /// <param name="operationIndex">Index associated with the operation.</param>
        /// <returns>ApiResponse of SearchResult</returns>
        public Agravity.Public.Client.ApiResponse<SearchResult> HttpGlobalSearchPostWithHttpInfo(AzSearchOptions azSearchOptions, bool? translations = default, string acceptLanguage = default, bool? expose = default, int operationIndex = 0)
        {
            // verify the required parameter 'azSearchOptions' is set
            if (azSearchOptions == null)
            {
                throw new Agravity.Public.Client.ApiException(400, "Missing required parameter 'azSearchOptions' when calling PublicSearchManagementApi->HttpGlobalSearchPost");
            }

            Agravity.Public.Client.RequestOptions localVarRequestOptions = new Agravity.Public.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = Agravity.Public.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            var localVarMultipartFormData = localVarContentType == "multipart/form-data";
            if (localVarContentType != null)
            {
                localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);
            }

            var localVarAccept = Agravity.Public.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null)
            {
                localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);
            }

            if (translations != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "translations", translations));
            }
            if (expose != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "expose", expose));
            }
            if (acceptLanguage != null)
            {
                localVarRequestOptions.HeaderParameters.Add("Accept-Language", Agravity.Public.Client.ClientUtils.ParameterToString(acceptLanguage)); // header parameter
            }
            localVarRequestOptions.Data = azSearchOptions;

            localVarRequestOptions.Operation = "PublicSearchManagementApi.HttpGlobalSearchPost";
            localVarRequestOptions.OperationIndex = operationIndex;

            // authentication (function_key) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("x-functions-key")))
            {
                localVarRequestOptions.HeaderParameters.Add("x-functions-key", this.Configuration.GetApiKeyWithPrefix("x-functions-key"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Post<SearchResult>("/search", localVarRequestOptions, this.Configuration);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("HttpGlobalSearchPost", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }

            return localVarResponse;
        }

        /// <summary>
        ///  This endpoint returns a configured max amount of results for search options in the request body.
        /// </summary>
        /// <exception cref="Agravity.Public.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="azSearchOptions">Search options for the request body.</param>
        /// <param name="translations">When default language should be returned and the translation dictionary is delivered. (Ignores the \&quot;Accept-Language\&quot; header) (optional)</param>
        /// <param name="acceptLanguage">The requested language of the response. If not matching it falls back to default language. (optional)</param>
        /// <param name="expose">This will expose the thumbnail asset blob incl. URL with SAS Token. (optional)</param>
        /// <param name="operationIndex">Index associated with the operation.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of SearchResult</returns>
        public async System.Threading.Tasks.Task<SearchResult> HttpGlobalSearchPostAsync(AzSearchOptions azSearchOptions, bool? translations = default, string acceptLanguage = default, bool? expose = default, int operationIndex = 0, System.Threading.CancellationToken cancellationToken = default)
        {
            Agravity.Public.Client.ApiResponse<SearchResult> localVarResponse = await HttpGlobalSearchPostWithHttpInfoAsync(azSearchOptions, translations, acceptLanguage, expose, operationIndex, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        ///  This endpoint returns a configured max amount of results for search options in the request body.
        /// </summary>
        /// <exception cref="Agravity.Public.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="azSearchOptions">Search options for the request body.</param>
        /// <param name="translations">When default language should be returned and the translation dictionary is delivered. (Ignores the \&quot;Accept-Language\&quot; header) (optional)</param>
        /// <param name="acceptLanguage">The requested language of the response. If not matching it falls back to default language. (optional)</param>
        /// <param name="expose">This will expose the thumbnail asset blob incl. URL with SAS Token. (optional)</param>
        /// <param name="operationIndex">Index associated with the operation.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (SearchResult)</returns>
        public async System.Threading.Tasks.Task<Agravity.Public.Client.ApiResponse<SearchResult>> HttpGlobalSearchPostWithHttpInfoAsync(AzSearchOptions azSearchOptions, bool? translations = default, string acceptLanguage = default, bool? expose = default, int operationIndex = 0, System.Threading.CancellationToken cancellationToken = default)
        {
            // verify the required parameter 'azSearchOptions' is set
            if (azSearchOptions == null)
            {
                throw new Agravity.Public.Client.ApiException(400, "Missing required parameter 'azSearchOptions' when calling PublicSearchManagementApi->HttpGlobalSearchPost");
            }


            Agravity.Public.Client.RequestOptions localVarRequestOptions = new Agravity.Public.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = Agravity.Public.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null)
            {
                localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);
            }

            var localVarAccept = Agravity.Public.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null)
            {
                localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);
            }

            if (translations != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "translations", translations));
            }
            if (expose != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "expose", expose));
            }
            if (acceptLanguage != null)
            {
                localVarRequestOptions.HeaderParameters.Add("Accept-Language", Agravity.Public.Client.ClientUtils.ParameterToString(acceptLanguage)); // header parameter
            }
            localVarRequestOptions.Data = azSearchOptions;

            localVarRequestOptions.Operation = "PublicSearchManagementApi.HttpGlobalSearchPost";
            localVarRequestOptions.OperationIndex = operationIndex;

            // authentication (function_key) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("x-functions-key")))
            {
                localVarRequestOptions.HeaderParameters.Add("x-functions-key", this.Configuration.GetApiKeyWithPrefix("x-functions-key"));
            }

            // make the HTTP request
            var localVarResponse = await this.AsynchronousClient.PostAsync<SearchResult>("/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("HttpGlobalSearchPost", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }

            return localVarResponse;
        }

        /// <summary>
        ///  This endpoint gives the status about the index and indexer.
        /// </summary>
        /// <exception cref="Agravity.Public.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="portalId">If the search should be redirected to a specific portal. (optional)</param>
        /// <param name="operationIndex">Index associated with the operation.</param>
        /// <returns>SearchAdminStatus</returns>
        public SearchAdminStatus HttpSearchAdminGetStatus(string portalId = default, int operationIndex = 0)
        {
            Agravity.Public.Client.ApiResponse<SearchAdminStatus> localVarResponse = HttpSearchAdminGetStatusWithHttpInfo(portalId);
            return localVarResponse.Data;
        }

        /// <summary>
        ///  This endpoint gives the status about the index and indexer.
        /// </summary>
        /// <exception cref="Agravity.Public.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="portalId">If the search should be redirected to a specific portal. (optional)</param>
        /// <param name="operationIndex">Index associated with the operation.</param>
        /// <returns>ApiResponse of SearchAdminStatus</returns>
        public Agravity.Public.Client.ApiResponse<SearchAdminStatus> HttpSearchAdminGetStatusWithHttpInfo(string portalId = default, int operationIndex = 0)
        {
            Agravity.Public.Client.RequestOptions localVarRequestOptions = new Agravity.Public.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = Agravity.Public.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            var localVarMultipartFormData = localVarContentType == "multipart/form-data";
            if (localVarContentType != null)
            {
                localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);
            }

            var localVarAccept = Agravity.Public.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null)
            {
                localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);
            }

            if (portalId != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "portal_id", portalId));
            }

            localVarRequestOptions.Operation = "PublicSearchManagementApi.HttpSearchAdminGetStatus";
            localVarRequestOptions.OperationIndex = operationIndex;

            // authentication (function_key) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("x-functions-key")))
            {
                localVarRequestOptions.HeaderParameters.Add("x-functions-key", this.Configuration.GetApiKeyWithPrefix("x-functions-key"));
            }

            // make the HTTP request
            var localVarResponse = this.Client.Get<SearchAdminStatus>("/searchadmin/status", localVarRequestOptions, this.Configuration);
            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("HttpSearchAdminGetStatus", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }

            return localVarResponse;
        }

        /// <summary>
        ///  This endpoint gives the status about the index and indexer.
        /// </summary>
        /// <exception cref="Agravity.Public.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="portalId">If the search should be redirected to a specific portal. (optional)</param>
        /// <param name="operationIndex">Index associated with the operation.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of SearchAdminStatus</returns>
        public async System.Threading.Tasks.Task<SearchAdminStatus> HttpSearchAdminGetStatusAsync(string portalId = default, int operationIndex = 0, System.Threading.CancellationToken cancellationToken = default)
        {
            Agravity.Public.Client.ApiResponse<SearchAdminStatus> localVarResponse = await HttpSearchAdminGetStatusWithHttpInfoAsync(portalId, operationIndex, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        ///  This endpoint gives the status about the index and indexer.
        /// </summary>
        /// <exception cref="Agravity.Public.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="portalId">If the search should be redirected to a specific portal. (optional)</param>
        /// <param name="operationIndex">Index associated with the operation.</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (SearchAdminStatus)</returns>
        public async System.Threading.Tasks.Task<Agravity.Public.Client.ApiResponse<SearchAdminStatus>> HttpSearchAdminGetStatusWithHttpInfoAsync(string portalId = default, int operationIndex = 0, System.Threading.CancellationToken cancellationToken = default)
        {

            Agravity.Public.Client.RequestOptions localVarRequestOptions = new Agravity.Public.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = Agravity.Public.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null)
            {
                localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);
            }

            var localVarAccept = Agravity.Public.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null)
            {
                localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);
            }

            if (portalId != null)
            {
                localVarRequestOptions.QueryParameters.Add(Agravity.Public.Client.ClientUtils.ParameterToMultiMap("", "portal_id", portalId));
            }

            localVarRequestOptions.Operation = "PublicSearchManagementApi.HttpSearchAdminGetStatus";
            localVarRequestOptions.OperationIndex = operationIndex;

            // authentication (function_key) required
            if (!string.IsNullOrEmpty(this.Configuration.GetApiKeyWithPrefix("x-functions-key")))
            {
                localVarRequestOptions.HeaderParameters.Add("x-functions-key", this.Configuration.GetApiKeyWithPrefix("x-functions-key"));
            }

            // make the HTTP request
            var localVarResponse = await this.AsynchronousClient.GetAsync<SearchAdminStatus>("/searchadmin/status", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("HttpSearchAdminGetStatus", localVarResponse);
                if (_exception != null)
                {
                    throw _exception;
                }
            }

            return localVarResponse;
        }

    }
}
