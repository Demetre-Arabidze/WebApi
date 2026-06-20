using Hotel_Reservation_WebAPI.Entities;
using Hotel_Reservation_WebAPI.Models.Authentication;
using Hotel_Reservation_WebAPI.Models.Booking;
using Hotel_Reservation_WebAPI.Models.Customer;
using Hotel_Reservation_WebAPI.Models.Hotel;
using Hotel_Reservation_WebAPI.Models.Review;
using Hotel_Reservation_WebAPI.Models.Room;
using Mapster;

namespace Hotel_Reservation_WebAPI.Mapping
{
    public class MappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<CreateHotelDto, Hotel>();

            config.NewConfig<UpdateHotelDto, Hotel>();

            config.NewConfig<Hotel, GetHotelDto>();

            config.NewConfig<Hotel, GetHotelWithDetailsDto>();



            config.NewConfig<CreateRoomDto, Room>();

            config.NewConfig<UpdateRoomDto, Room>();

            config.NewConfig<Room, GetRoomDto>();



            config.NewConfig<CreateCustomerDto, Customer>();

            config.NewConfig<Customer, GetCustomerDto>();




            config.NewConfig<CreateReviewDto, Review>();

            config.NewConfig<UpdateReviewDto, Review>();

            config.NewConfig<Review, GetReviewDto>()
                .Map(dest => dest.CustomerName,
                     src => src.Customer.Name);


            config.NewConfig<CreateBookingDto, Booking>();

            config.NewConfig<UpdateBookingDto, Booking>();

            config.NewConfig<Booking, GetBookingDto>()
                .Map(dest => dest.CustomerName,
                     src => src.Customer.Name)

                .Map(dest => dest.RoomName,
                     src => src.Room.Name)

                .Map(dest => dest.HotelName,
                     src => src.Room.Hotel.Name);

            config.NewConfig<RegistrationRequestDto, ApplicationUser>()
                .Map(dest => dest.UserName, src => src.Email)
                .Map(dest => dest.NormalizedUserName, src => src.Email.ToUpper())
                .Map(dest => dest.Email, src => src.Email)
                .Map(dest => dest.NormalizedEmail, src => src.Email.ToUpper());
        }
    }
}
