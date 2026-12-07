namespace Empire_ERP.Models
{
    public class AboutUsContent
    {
        public string HeroKicker { get; set; } = string.Empty;
        public string HeroTitle { get; set; } = string.Empty;
        public string HeroTagline { get; set; } = string.Empty;
        public List<string> Chips { get; set; } = new List<string>();

        public string WhoWeAreTitle { get; set; } = string.Empty;
        public string WhoWeAreParagraph1 { get; set; } = string.Empty;
        public string WhoWeAreParagraph2 { get; set; } = string.Empty;

        public string ServicesTitle { get; set; } = string.Empty;
        public List<AboutUsServiceItem> Services { get; set; } = new List<AboutUsServiceItem>();

        public string ContactTitle { get; set; } = string.Empty;
        public string AddressLabel { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string PhoneLabel { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string PhoneFaxLabel { get; set; } = string.Empty;
        public string PhoneFax { get; set; } = string.Empty;
        public string EmailLabel { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }

    public class AboutUsServiceItem
    {
        public string Title { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
