using System.ComponentModel.DataAnnotations;

namespace Partner_app.ViewModels.Common
{
    public class LoginViewModels
    {
        public int OTPId { get; set; }
        [Required(ErrorMessage = " Enter Phone number ")]
        [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Enter a valid 10-digit mobile number")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "Phone number must be exactly 10 digits")]
        public string PhoneNumber { get; set; }
        public string OTP { get; set; }
        public int IsUsed { get; set; }
        public DateTime ExpiryTime { get; set; } = DateTime.Now;
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int User_Type_Id { get; set; }
    }

    public class MFViewModels
    {
        public int MfId { get; set; }

        public int Slno { get; set; }

        public string TableName { get; set; }

        public string ShortCode { get; set; }

        public string ParameterName { get; set; }

        public string ParameterValue { get; set; }

        public string ParameterValue1 { get; set; }

        public string Others { get; set; }
        public int OrdersCount { get; set; }
        public int BookingCount { get; set; }

    }

    public class UserMasterViewModels
    {
        public int UserID { get; set; }
        public int User_Type_Id { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Email { get; set; }
        public string UserName { get; set; }
        public string PhoneNumber { get; set; }
        public string Password { get; set; } = "";
        public string ProfileImage { get; set; } = "";
        public DateTime DateOfBirth { get; set; } = DateTime.Now;
        public string Gender { get; set; } = "";
        public DateTime LoginTime { get; set; } = DateTime.Now;
        public int IsEmailVerified { get; set; }
        public int IsPhoneVerified { get; set; }
    }

}
