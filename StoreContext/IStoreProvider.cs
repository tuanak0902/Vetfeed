namespace Vetfeed.StoreContext
{
    public interface IStoreProvider
    {
        Guid? StoreId { get; }
        bool IsSystemAdmin { get; }
    }
}