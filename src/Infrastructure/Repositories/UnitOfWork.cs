namespace ECommerceAPI.Infrastructure.Repositories;

using ECommerceAPI.Domain.Entities;
using ECommerceAPI.Domain.Interfaces;
using ECommerceAPI.Infrastructure.Data;

public class UnitOfWork(AppDbContext db) : IUnitOfWork
{
    // Lazy initialization — sadece kullanılan repo oluşturulur
    private IRepository<Product>?  _products;
    private IRepository<Category>? _categories;
    private IRepository<Order>?    _orders;
    private IRepository<User>?     _users;

    public IRepository<Product>  Products   => _products  ??= new Repository<Product>(db);
    public IRepository<Category> Categories => _categories??= new Repository<Category>(db);
    public IRepository<Order>    Orders     => _orders    ??= new Repository<Order>(db);
    public IRepository<User>     Users      => _users     ??= new Repository<User>(db);

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
        => db.SaveChangesAsync(ct);

    public void Dispose() => db.Dispose();
}