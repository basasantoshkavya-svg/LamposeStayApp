using System.ComponentModel.DataAnnotations;

namespace Partner_app.ViewModels.Food
{
    public class BankDetailsViewModels
    {
        public int BANK_ID { get; set; }
        public int USER_ID { get; set; }
        [Required(ErrorMessage = "Bank Name Required")]
        [StringLength(150)]
        public string BANK_NAME { get; set; } = "";
        [Required(ErrorMessage = "Account Number is required")]
        [StringLength(18, MinimumLength = 9, ErrorMessage = "Account Number must be between 9 and 18 digits")]
        public string ACCOUNT_NUMBER { get; set; }
        [Required(ErrorMessage = "IFSC Code is required")]
        //[RegularExpression(@"^[A-Z]{4}0[A-Z0-9]{6}$", ErrorMessage = "Invalid IFSC Code")]
        public string IFSC_CODE { get; set; }
        [Required(ErrorMessage = "Account Holder Name Required")]
        [StringLength(150)]
        public string ACCOUNT_HOLDER_NAME { get; set; } = "";
        public string BRANCH_NAME { get; set; } = "";
        public string UPI_ID { get; set; } = "";
        public int BANK_VERIFIED { get; set; }
        public int IS_SUBMIT { get; set; }
    }
}
