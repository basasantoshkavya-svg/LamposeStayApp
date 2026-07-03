using Partner_app.ViewModels.Stay;

namespace Partner_app.Services.StayIn
{
    public interface IBookingMasterServices
    {
        Task<int> AddUpdate_Booking(BookingMasterViewModels bookingVm);
        Task<BookingMasterViewModels> BOOKING_MASTER_BYID(int BOOKING_ID);
        Task<IList<BookingMasterViewModels>> GETLIST_STP_BOOKING_MASTER(int PROPERTY_ID, int USER_ID, int id , string SearchText);

        Task<BookingMasterViewModels> GET_PoP_BOOKING_MASTER_BYID(int PROPERTY_ID, int BOOKING_STATUS);
    }
}
