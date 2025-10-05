using CleanArchitecture.Domain.Common;

namespace CleanArchitecture.Domain
{
    public class Director : BaseDomainModel
    {
        public string? Name { get; set; }
        public string? Lastname { get; set; }

        public int videoId { get; set; }
        public virtual Video? Video { get; set; }

    }
}
