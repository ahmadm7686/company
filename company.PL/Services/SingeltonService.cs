namespace company.PL.Services
{
    public class SingeltonService : ISingeltonService
    {
        public SingeltonService()
        {
            Guid = Guid.NewGuid();
        }
        public Guid Guid { get; set; }
        public string GetGuid()
        {
            return Guid.ToString();
        }
    
    }
}
