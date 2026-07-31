namespace CafeManagementDDD.ServiceExtension
{
    public static class PaginationExtension
    {
        public static IQueryable<T> ApplyPagination<T>(
            this IQueryable<T> query,
            int pageNumer ,
            int pageSize)
        {
            return query.
                Skip((pageNumer - 1 ) * pageSize).   
                Take( pageSize);
            // atlanacak sayfa sayısını hesapla queryden bu kadar veriyi atla sadece pagesize sayfa saysısı kadar veri al take sonucu döndür 
        }
    }
}
