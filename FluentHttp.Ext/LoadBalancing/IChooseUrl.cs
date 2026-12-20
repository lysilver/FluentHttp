namespace FluentHttp.Ext.LoadBalancing
{
    public interface IChooseUrl
    {
        string? GetUrl(string appId, ClusterConfig cluster);
    }
}