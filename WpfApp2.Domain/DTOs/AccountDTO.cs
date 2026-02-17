namespace WpfApp2.Domain.DTOs
{
    public class AccountDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Group { get; set; }
        public decimal Balance { get; set; }
        public int? UserId { get; set; }
        public int CompanyId { get; set; }
    }
}
