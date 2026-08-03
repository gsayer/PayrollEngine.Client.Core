using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Task = System.Threading.Tasks.Task;
using PayrollEngine.Data;
using PayrollEngine.Client.Model;

namespace PayrollEngine.Client.Service.Api;

/// <summary>Payroll tenant service</summary>
public class TenantService : ServiceBase, ITenantService
{
    /// <summary>Initializes a new instance of the <see cref="TenantService"/> class</summary>
    /// <param name="httpClient">The Payroll http client</param>
    public TenantService(PayrollHttpClient httpClient) :
        base(httpClient)
    {
    }

    /// <inheritdoc />
    public virtual async Task<List<T>> QueryAsync<T>(RootServiceContext context, Query query = null) where T : class, ITenant
    {
        ArgumentNullException.ThrowIfNull(context);

        query ??= new();
        query.Result = QueryResultType.Items;
        var url = query.AppendQueryString(TenantApiEndpoints.TenantsUrl());
        return await HttpClient.GetCollectionAsync<T>(url);
    }

    /// <inheritdoc />
    public virtual async Task<long> QueryCountAsync(RootServiceContext context, Query query = null)
    {
        ArgumentNullException.ThrowIfNull(context);

        query ??= new();
        query.Result = QueryResultType.Count;
        var url = query.AppendQueryString(TenantApiEndpoints.TenantsUrl());
        return await HttpClient.GetAsync<long>(url);
    }

    /// <inheritdoc />
    public virtual async Task<QueryResult<T>> QueryResultAsync<T>(RootServiceContext context, Query query = null) where T : class, ITenant
    {
        ArgumentNullException.ThrowIfNull(context);

        query ??= new();
        query.Result = QueryResultType.ItemsWithCount;
        var url = query.AppendQueryString(TenantApiEndpoints.TenantsUrl());
        return await HttpClient.GetAsync<QueryResult<T>>(url);
    }

    /// <inheritdoc />
    public virtual async Task<T> GetAsync<T>(RootServiceContext context, int tenantId) where T : class, ITenant
    {
        ArgumentNullException.ThrowIfNull(context);
        if (tenantId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(tenantId));
        }

        return await HttpClient.GetAsync<T>(TenantApiEndpoints.TenantUrl(tenantId));
    }

    /// <inheritdoc />
    public virtual async Task<T> GetAsync<T>(RootServiceContext context, string identifier) where T : class, ITenant
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentException.ThrowIfNullOrWhiteSpace(identifier);

        // query single item
        var query = QueryFactory.NewIdentifierQuery(identifier);
        var uri = query.AppendQueryString(TenantApiEndpoints.TenantsUrl());
        return await HttpClient.GetSingleAsync<T>(uri);
    }

    /// <inheritdoc />
    public virtual async Task<T> CreateAsync<T>(RootServiceContext context, T tenant) where T : class, ITenant
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(tenant);

        return await HttpClient.PostAsync(TenantApiEndpoints.TenantsUrl(), tenant);
    }

    /// <inheritdoc />
    public virtual async Task UpdateAsync<T>(RootServiceContext context, T tenant) where T : class, ITenant
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(tenant);

        await HttpClient.PutAsync(TenantApiEndpoints.TenantsUrl(), tenant);
    }

    /// <inheritdoc />
    public virtual async Task DeleteAsync(RootServiceContext context, int tenantId)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (tenantId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(tenantId));
        }

        await HttpClient.DeleteAsync(TenantApiEndpoints.TenantsUrl(), tenantId);
    }

    /// <inheritdoc />
    public virtual async Task<List<TAction>> GetSystemScriptActionsAsync<TAction>(int tenantId,
        FunctionType functionType)
        where TAction : ActionInfo
    {
        var url = TenantApiEndpoints.TenantActionsUrl(tenantId)
            .AddQueryString(nameof(functionType), functionType);
        return await HttpClient.GetCollectionAsync<TAction>(url);
    }

    /// <inheritdoc />
    public virtual async Task<List<TAction>> GetSystemScriptActionPropertiesAsync<TAction>(int tenantId,
        FunctionType functionType, bool readOnly = true)
        where TAction : ActionInfo
    {
        var url = TenantApiEndpoints.TenantActionPropertiesUrl(tenantId)
            .AddQueryString(nameof(functionType), functionType)
            .AddQueryString(nameof(readOnly), readOnly);
        return await HttpClient.GetCollectionAsync<TAction>(url);
    }

    /// <inheritdoc/>
    public virtual async Task<DataTable> ExecuteReportQueryAsync(int tenantId, string methodName,
        string culture, Dictionary<string, string> parameters = null)
    {
        if (tenantId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(tenantId));
        }
        ArgumentException.ThrowIfNullOrWhiteSpace(methodName);

        var uri = TenantApiEndpoints.TenantQueriesUrl(tenantId)
            .AddQueryString(nameof(methodName), methodName)
            .AddQueryString(nameof(culture), culture);
        // use of POST instead of GET according RFC7231
        // https://datatracker.ietf.org/doc/html/rfc7231#section-4.3.1
        return parameters != null && parameters.Any() ?
            await HttpClient.PostAsync<Dictionary<string, string>, DataTable>(uri, parameters) :
            await HttpClient.PostAsync<DataTable>(uri);
    }

    #region Shared Regulations

    /// <inheritdoc />
    public virtual async Task<List<T>> GetSharedRegulationsAsync<T>(int tenantId, int? divisionId) where T : class, IRegulation
    {
        if (tenantId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(tenantId));
        }

        var url = TenantApiEndpoints.TenantSharedRegulationsUrl(tenantId)
            .AddQueryString(nameof(divisionId), divisionId);
        return await HttpClient.GetCollectionAsync<T>(url);
    }

    #endregion

    #region Attributes

    /// <inheritdoc />
    public virtual async Task<string> GetAttributeAsync(RootServiceContext context, int tenantId, string attributeName)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (tenantId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(tenantId));
        }
        ArgumentException.ThrowIfNullOrWhiteSpace(attributeName);

        return await HttpClient.GetAttributeAsync(TenantApiEndpoints.TenantAttributeUrl(tenantId, attributeName));
    }

    /// <inheritdoc />
    public virtual async Task SetAttributeAsync(RootServiceContext context, int tenantId, string attributeName, string attributeValue)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (tenantId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(tenantId));
        }
        ArgumentException.ThrowIfNullOrWhiteSpace(attributeName);

        await HttpClient.PostAttributeAsync(
            TenantApiEndpoints.TenantAttributeUrl(tenantId, attributeName), attributeValue);
    }

    /// <inheritdoc />
    public virtual async Task DeleteAttributeAsync(RootServiceContext context, int tenantId, string attributeName)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (tenantId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(tenantId));
        }
        ArgumentException.ThrowIfNullOrWhiteSpace(attributeName);

        await HttpClient.DeleteAttributeAsync(
            TenantApiEndpoints.TenantAttributeUrl(tenantId, attributeName));
    }

    #endregion

}
