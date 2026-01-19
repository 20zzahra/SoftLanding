using soft_landing.Models.Common;

namespace soft_landing.Models;

public class Designation : BaseEntity
{
    public string Name { get; set; }

    public List<Worker> Workers { get; set; }
}
