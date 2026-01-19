
using soft_landing.Models.Common;

namespace soft_landing.Models;

public class Worker : BaseEntity
{
    public string Fullname { get; set; }

    public string Designation { get; set; }

    public string ImageUrl { get; set; }

    public string Description { get; set; }

    public int DesignationId { get; set; }
}
