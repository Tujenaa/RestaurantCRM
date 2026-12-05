using System;

namespace RestaurantCRM.BusinessLogic.DTOs
{
    public class CreateBackupRequest
    {
        public string? Note { get; set; }
    }

    public class RestoreBackupRequest
    {
        public string FileName { get; set; } = null!;
    }
}
