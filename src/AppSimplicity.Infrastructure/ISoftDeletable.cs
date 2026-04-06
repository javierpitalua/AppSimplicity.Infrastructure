using System;

namespace Infrastructure
{
    public interface ISoftDeletable
    {
        bool Active { get; set; }

        DateTimeOffset? DeactivatedOn { get; set; }

        string DeactivatedBy { get; set; }
    }
}
