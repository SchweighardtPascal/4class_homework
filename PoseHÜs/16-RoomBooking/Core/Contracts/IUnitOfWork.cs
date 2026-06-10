namespace Core.Contracts;

using Base.Core.Contracts;

public interface IUnitOfWork : IBaseUnitOfWork
{
    public IRoomRepository Rooms { get; }
    public IBookingRepository Bookings { get; }
    public ICustomerRepository Customers { get; }
    
}