namespace Black_Coffee_Cafe.Options
{
    public class StripeOptions
    {
        public const string SectionName = "Stripe";

        public string SecretKey { get; set; } = string.Empty;
        public string PubKey { get; set; } = string.Empty;
    }
}
